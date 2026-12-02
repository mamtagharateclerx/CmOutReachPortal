// preventing page from redirecting
window.addEventListener("dragover", function (e) {
  e = e || event;
  console.log(e);
  if (e.target.tagName != "INPUT") { // check which element is our target
    e.preventDefault();
  }
}, false);
window.addEventListener("drop", function (e) {
  e = e || event;
  console.log(e);
  if (e.target.tagName != "INPUT") { // check which element is our target
    e.preventDefault();
  }
}, false);


var $fileInput = $('.fileInput');
var $droparea = $('.customFileUplod');


// highlight drag area
$fileInput.on('dragenter focus click', function () {
  $("body").addClass("fileFocus");
  $droparea.addClass('is-active');
});


// back to normal state
$fileInput.on('dragleave blur drop', function () {
  $droparea.removeClass('is-active');
  $("body").removeClass("fileFocus");

});

 // change inner text
$fileInput.on('change', function () {
  var filesCount = $(this)[0].files.length;
  var $textContainer = $(this).prev();

  if (filesCount === 1) {
    // if single file is selected, show file name
    var fileName = $(this).val().split('\\').pop();
    $textContainer.text(fileName);
    $(".afterUpload").fadeIn();
    $('.createWdiv').fadeIn();
    $(".beforeUpload").hide();
    setTimeout(function () {
      $(".afterUpload").hide();
      $(".beforeUpload").show();
    }, 3000);


  } else {
    // otherwise show number of files
    $textContainer.text(filesCount + ' files selected');
  }
});
$(".selectBtn").click(function () {

  // $fileInput.click();
  $droparea.removeClass('is-active');
  $("body").removeClass("fileFocus");
});
