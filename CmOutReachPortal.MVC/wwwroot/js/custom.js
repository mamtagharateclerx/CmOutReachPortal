// JavaScript Document


// -- Page Loader Start Here-------------------
//setTimeout(function () {
//  $('#pageLoad').fadeOut();
//  $("body").removeClass("overflow-hidden");
//}, 500);

// -- Page Loader End Here-------------------


// -- Highight Slected DropDown
$(document).ready(function () {


  $('select').change(function () {
    $(this).find(':selected').parent().addClass('filterSelected');
  });


  // -- Calculator Popup Start Here-------------------
  $(document).on('click', function (event) {
    if (!$(event.target).closest('.hoverBody').length) {
      $(".hoverBodyvisible").removeClass("show");
      $(".blueBtn").addClass("collapsed");
    }

    if (!$(event.target).closest('ul.clickablelist li').length) {
      $("ul.clickablelist li").removeClass("showData");
    }

  });


  // -- clickablelist Popup Start Here-------------------
  $(document).on('mouseout', function (event) {
    if (!$(event.target).closest('ul.clickablelist').length) {
      $("ul.clickablelist li").removeClass("showData");
    }

  });


  /*================tooltip Start===========*/
  $('[data-toggle="tooltip"]').tooltip({
    trigger: 'hover'
  })
  /*================tooltip Start===========*/


    // INITIALIZE DATEPICKER PLUGIN
    $('.input-datepicker').datepicker({
      clearBtn: false,
      //			startView:"",
      //			minViewMode:"",
      //			orientation: "bottom",
      //			immediateUpdates: true,
      //		    todayBtn: true,
      format: "dd M yyyy",
      todayHighlight: false
  
  
    }).datepicker("setDate1", "0").on('changeDate', function () {
      $(this).datepicker('hide');
      $("body").removeClass('openDatepicker');
    });


  $(".dateCss input").click(function (e) {
    $("body").addClass('openDatepicker');
    e.stopPropagation();
  });

  // Hide dropdown menu on click outside
  $(document).on("click", function (event) {
    if (!$(event.target).closest(".dateCss input").length) {
      $("body").removeClass('openDatepicker');

    }
  });


}); // -- Document Ready End
