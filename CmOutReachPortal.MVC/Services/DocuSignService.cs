using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Domain.Models;
using DocuSign.eSign.Api;
using DocuSign.eSign.Client;
using DocuSign.eSign.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using static DocuSign.eSign.Client.Auth.OAuth;

namespace CmOutReachPortal.MVC.Services
{
    public class DocuSignService : IDocuSignService
    {
        private readonly IAppSettingsRepository _appSettingsRepo;

        public DocuSignService(IAppSettingsRepository appSettingsRepo)
        {
            _appSettingsRepo = appSettingsRepo;
        }

        public string SendEnvelope(string signerEmail, string signerName, string emailSubject, string emailBlurb, byte[] pdfBytes)
        {
            var config = _appSettingsRepo.GetDocuSignConfig();

            var accessToken = GetAccessToken(config);

            // Resolve account base URI
            var oauthClient = new DocuSignClient();
            oauthClient.SetOAuthBasePath(config.AuthServer);
            var userInfo = oauthClient.GetUserInfo(accessToken.access_token);
            var acct = userInfo.Accounts.FirstOrDefault()
                       ?? throw new InvalidOperationException("No DocuSign account found for this user.");

            // Build authenticated REST API client
            var apiClient = new DocuSignClient(acct.BaseUri + "/restapi");
            apiClient.Configuration.DefaultHeader.Add("Authorization", "Bearer " + accessToken.access_token);

            var envelope     = BuildEnvelope(signerEmail, signerName, emailSubject, emailBlurb, pdfBytes, config);
            var envelopesApi = new EnvelopesApi(apiClient);
            var summary      = envelopesApi.CreateEnvelope(acct.AccountId, envelope);

            return summary.EnvelopeId;
        }

        private OAuthToken GetAccessToken(DocuSignConfig config)
        {
            //string clientId           = DecryptKey(config.ClientId);
            //string impersonatedUserId = DecryptKey(config.ImpersonatedUserId);
            string clientId           = config.ClientId;
            string impersonatedUserId = config.ImpersonatedUserId;
            byte[] privateKeyBytes    = File.ReadAllBytes(config.PrivateKeyFile);

            OAuthToken token = null;
            int tries = 0;
            while (tries <= 3 && token is null)
            {
                try
                {
                    var client = new DocuSignClient();
                    token = client.RequestJWTUserToken(
                        clientId,
                        impersonatedUserId,
                        config.AuthServer,
                        privateKeyBytes,
                        1,
                        new List<string> { "signature", "impersonation" });
                }
                catch (ApiException apiEx)
                {
                    if (apiEx.Message.Contains("consent_required"))
                        throw new InvalidOperationException(
                            "DocuSign consent required. Please authorize the integration key for impersonation.", apiEx);
                }
                tries++;
            }

            if (token is null)
                throw new InvalidOperationException("Failed to obtain DocuSign access token after multiple attempts.");

            return token;
        }

        private static EnvelopeDefinition BuildEnvelope(string signerEmail, string signerName, string emailSubject, string emailBlurb, byte[] pdfBytes, DocuSignConfig config)
        {
            return new EnvelopeDefinition
            {
                EmailSubject = emailSubject,
                EmailBlurb   = emailBlurb,
                Notification = new Notification
                {
                    UseAccountDefaults = "false",
                    Reminders = new Reminders
                    {
                        ReminderEnabled   = "true",
                        ReminderDelay     = config.ReminderDelay,
                        ReminderFrequency = config.ReminderFrequency
                    },
                    //Expirations = new Expirations
                    //{
                    //    ExpireEnabled = "true",
                    //    ExpireAfter   = config.ExpireAfter,
                    //    ExpireWarn    = config.ExpireWarn
                    //}
                },
                Documents = new List<DocuSign.eSign.Model.Document>
                {
                    new DocuSign.eSign.Model.Document
                    {
                        DocumentBase64 = Convert.ToBase64String(pdfBytes),
                        Name           = "Review Document",
                        FileExtension  = "pdf",
                        DocumentId     = "1"
                    }
                },
                Recipients = new Recipients
                {
                    Signers = new List<Signer>
                    {
                        new Signer
                        {
                            Email        = signerEmail,
                            Name         = signerName,
                            RecipientId  = "1",
                            RoutingOrder = "1",
                            Tabs = new Tabs
                            {
                                SignHereTabs = new List<SignHere>
                                {
                                    new SignHere
                                    {
                                        AnchorString  = "/sn1/",
                                        AnchorUnits   = "pixels",
                                        AnchorYOffset = "0",
                                        AnchorXOffset = "0"
                                    }
                                }
                            }
                        }
                    }
                },
                Status = "sent"
            };
        }

        private static string DecryptKey(string cipherText)
        {
            try
            {
                const string masterKey = "eClerx-Aware#123";
                cipherText = cipherText.Replace(" ", "+");
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using var aes = Aes.Create();
                var pdb = new Rfc2898DeriveBytes(masterKey,
                    new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                aes.Key = pdb.GetBytes(32);
                aes.IV  = pdb.GetBytes(16);
                using var ms = new MemoryStream();
                using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                return Encoding.Unicode.GetString(ms.ToArray());
            }
            catch
            {
                // Value is plain text (not encrypted) — return as-is
                return cipherText;
            }
        }
    }
}
