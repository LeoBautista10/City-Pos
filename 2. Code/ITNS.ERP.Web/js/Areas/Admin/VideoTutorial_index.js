'use strict';
$(start);

function start() {
  
    $('.viewVideo').click(help);
    $('.closeModalHelp').click(CloseModalHelp);
}

function CloseModalHelp() {
    $('#videoHelp').get(0).pause();
}

function help(e) {

    var val = $(this).parent();
    var NameVideo = $(val).find('input[data-video]').val();
    
        

    var tv_main_channel = $('#VideSource');
    var video_block = $('#videoHelp');
    var TituloModal = "";

    tv_main_channel.attr('src', js_data.path + NameVideo);
    TituloModal = $(val).find('input[data-Name]').val();



    $('#ModalHelpTittle').text(TituloModal);
    video_block.get(0).load();
    video_block.get(0).play();
    $("#HelpModal").appendTo('body').modal('show');
}
