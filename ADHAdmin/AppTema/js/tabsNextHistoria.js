function next(n) {
    if (n == 0) {
        $("#tabHijoF1").removeClass("hidden");
    }

    if (n == 00) {
        $("#tab1").removeClass("hidden");
        $("#tabHijoF2").addClass("hidden");
    }
    if (n == 000) {
        $("#tabHijoHL1").removeClass("hidden");
        $("#tabHijoF2").addClass("hidden");
    }
  
    /*
    *ficha de indentificacion
    * Hace referencia al icono principal del modulo
    * Se asegura de que este activado el primer menu
    * Se asegura de que este desactivado el segundo menu
    * Habilita todo el panel (tab1)
    */
    if (n == 1) {
        $("#iTab").addClass("resp-tab-active");
        $("#iTabSub").addClass("resp-tab-active");
        $("#iTabSub2").removeClass("resp-tab-active");
        $("#tabHijoF1").addClass("resp-tab-content-active");
        $("#tabHijoF1").removeClass("hidden");
        $("#tabHijoF2").removeClass("resp-tab-content-active");
        $("#tabHijoF2").addClass("hidden");
        $("#tab1").addClass("resp-tab-content-active");
        $("#tab1").removeClass("hidden");

        //Esconde el resto de formularios.
        $("#tab2").addClass("hidden");
        $("#tab3").addClass("hidden");
        $("#tab4").addClass("hidden");
        $("#tab5").addClass("hidden");
        $("#tab6").addClass("hidden");
        $("#tab7").addClass("hidden");
        $("#tab8").addClass("hidden");
        $("#tab9").addClass("hidden");
        $("#tab10").addClass("hidden");
        $("#tab11").addClass("hidden");
        $("#tab12").addClass("hidden");
    }
    /*
    * ficha de indentificacion
    * Hace referencia al primer modulo (Datos personales)
    * Se asegura de el menu este activado.
    * Se asegura de que este desactivado el segundo menu (Datos laborales)
    * Habilita todo el panel (tab1)
    * También se utiliza este metodo para el boton Anterior del modulo (Datos laborales)
    */
    if (n == 2) {
        $("#iTabSub").addClass("resp-tab-active");
        $("#iTabSub2").removeClass("resp-tab-active");
        $("#tabHijoF1").addClass("resp-tab-content-active");
        $("#tabHijoF1").removeClass("hidden");
        $("#tabHijoF2").removeClass("resp-tab-content-active");
        $("#tabHijoF2").addClass("hidden");
        $("#tab1").addClass("resp-tab-content-active");
        $("#tab1").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
    * ficha de indentificacion
    * Hace referencia al segundo modulo (Datos laborales)
    * Se asegura de el menu este activado.
    * Se asegura de que este desactivado el primer menu (Datos personales)
    * Habilita todo el panel (tab1)
    * Tambien se utiliza este metodo para el boton Siguiente del modulo (Datos personales)
    */
    if (n == 3) {
        $("#iTabSub2").addClass("resp-tab-active");
        $("#iTabSub").removeClass("resp-tab-active");
        $("#tabHijoF2").addClass("resp-tab-content-active");
        $("#tabHijoF2").removeClass("hidden");
        $("#tabHijoF1").removeClass("resp-tab-content-active");
        $("#tabHijoF1").addClass("hidden");
        $("#tab1").addClass("resp-tab-content-active");
        $("#tab1").removeClass("hidden");

        //Esconde el resto de formularios.
        $("#tab2").addClass("hidden");
        $("#tab3").addClass("hidden");
        $("#tab4").addClass("hidden");
        $("#tab5").addClass("hidden");
        $("#tab6").addClass("hidden");
        $("#tab7").addClass("hidden");
        $("#tab8").addClass("hidden");
        $("#tab9").addClass("hidden");
        $("#tab10").addClass("hidden");
        $("#tab11").addClass("hidden");
        $("#tab12").addClass("hidden");
    }

   
    /*
    * Ficha de indentificacion
    * Hace referencia al boton siguiente del segundo modulo (Datos laborales)
    * Se asegura d borrar toda referencia del modulo Ficha de identificacion
    * Activa el segundo modulo en la lista (Historia laboral)
    * Habilita el submodulo (Actividad laboral), su panel y su icono principal
    */
    if (n == 4) {
        $("#iTab").removeClass("resp-tab-active");
        $("#iTabSub2").removeClass("resp-tab-active");
        $("#tabHijoF2").removeClass("resp-tab-content-active");
        $("#tabHijoF2").addClass("hidden");
        $("#tab1").removeClass("resp-tab-content-active");
        $("#tab1").addClass("hidden");
        ////////////////////////////////////////////
        $("#lTab").addClass("resp-tab-active");
        $("#lTabSub").addClass("resp-tab-active");
        $("#lTabSub2").removeClass("resp-tab-active");
        $("#tabHijoHL1").addClass("resp-tab-content-active");
        $("#tabHijoHL1").removeClass("hidden");
        $("#tabHijoHL2").removeClass("resp-tab-content-active");
        $("#tabHijoHL2").addClass("hidden");
        $("#tab2").addClass("resp-tab-content-active");
        $("#tab2").removeClass("hidden");
    }

    /*
    * Historial Laboral
    * Hace referencia al icono principal del modulo 
    * Se asegura de que este activado el primer menu (Actividad laboral)
    * Se asegura de que este desactivado el segundo menu (Exposicion a agentes)
    * Habilita todo el panel (tab2)
    */
    if (n == 5) {
        $("#lTab").addClass("resp-tab-active");
        $("#lTabSub").addClass("resp-tab-active");
        $("#lTabSub2").removeClass("resp-tab-active");
        $("#tabHijoHL1").addClass("resp-tab-content-active");
        $("#tabHijoHL1").removeClass("hidden");
        $("#tabHijoHL2").removeClass("resp-tab-content-active");
        $("#tabHijoHL2").addClass("hidden");
        $("#tab2").addClass("resp-tab-content-active");
        $("#tab2").removeClass("hidden");
    }

    /*
    * Historial Laboral
    * Hace referencia al primer submodulo (Actividad laboral)
    * Se asegura de que este activada la opcion y el panel de (Actividad laboral)
    * Se asegura de que este desactivado el segundo submodulo (Exposicion a agentes)
    * Habilita todo el panel (tab2)
    * Tambien se utiliza para el boton (Anterior) que se encuentra en el submodulo
    * (Exposicion a Agentes)
    */
    if (n == 6) {
        $("#lTabSub").addClass("resp-tab-active");
        $("#lTabSub2").removeClass("resp-tab-active");
        $("#tabHijoHL1").addClass("resp-tab-content-active");
        $("#tabHijoHL1").removeClass("hidden");
        $("#tabHijoHL2").removeClass("resp-tab-content-active");
        $("#tabHijoHL2").addClass("hidden");
        $("#tab2").addClass("resp-tab-content-active");
        $("#tab2").removeClass("hidden");

        //Esconde el resto de formularios.
        $("#tab1").addClass("hidden");
        $("#tab3").addClass("hidden");
        $("#tab4").addClass("hidden");
        $("#tab5").addClass("hidden");
        $("#tab6").addClass("hidden");
        $("#tab7").addClass("hidden");
        $("#tab8").addClass("hidden");
        $("#tab9").addClass("hidden");
        $("#tab10").addClass("hidden");
        $("#tab11").addClass("hidden");
        $("#tab12").addClass("hidden");

        $("#tab1").removeClass("resp-tab-content-active");
        $("#tab3").removeClass("resp-tab-content-active");
        $("#tab4").removeClass("resp-tab-content-active");
        $("#tab4").removeClass("resp-tab-content-active");
        $("#tab6").removeClass("resp-tab-content-active");
        $("#tab7").removeClass("resp-tab-content-active");
        $("#tab8").removeClass("resp-tab-content-active");
        $("#tab9").removeClass("resp-tab-content-active");
        $("#tab10").removeClass("resp-tab-content-active");
        $("#tab11").removeClass("resp-tab-content-active");
        $("#tab12").removeClass("resp-tab-content-active");
    }

    /*
    * Historial Laboral
    * Hace referencia al segundo submodulo (Exposicion a agentes)
    * Se asegura de que este activada la opcion y el panel de (Exposicion a agentes)
    * Se asegura de que este desactivado el primer submodulo (Actividad laboral)
    * Habilita todo el panel (tab2)
    * Tambien se utiliza para el boton (siguiente) que se encuentra en el submodulo
    * (Actividad laboral)
    */
    if (n == 7) {
        $("#lTabSub2").addClass("resp-tab-active");
        $("#lTabSub").removeClass("resp-tab-active");
        $("#tabHijoHL2").addClass("resp-tab-content-active");
        $("#tabHijoHL2").removeClass("hidden");
        $("#tabHijoHL1").removeClass("resp-tab-content-active");
        $("#tabHijoHL1").addClass("hidden");
        $("#tab2").addClass("resp-tab-content-active");
        $("#tab2").removeClass("hidden");
    }

    /*
    * Historial Laboral
    * Se utiliza para regresar a Ficha de Indentificacion
    * Hace referencia al primer submodulo (Actividad laboral) el boton (Anterior)
    * Deshabilita todo el panel (tab2)
    * Habilita todo el panel (tab1)
    * Habilita las opciones de (Ficha de identificaciion)
    */
    if (n == 8) {
        $("#lTab").removeClass("resp-tab-active");
        $("#lTabSub").removeClass("resp-tab-active");
        $("#tabHijoF1").removeClass("resp-tab-content-active");
        $("#tabHijoF1").addClass("hidden");
        $("#tab2").removeClass("resp-tab-content-active");
        $("#tab2").addClass("hidden");
        ////////////////////////////////////////////
        $("#iTab").addClass("resp-tab-active");
        $("#iTabSub").removeClass("resp-tab-active");
        $("#tabHijoF2").removeClass("resp-tab-content-active");
        $("#iTabSub2").addClass("resp-tab-active");
        $("#tabHijoF2").addClass("resp-tab-content-active");
        $("#tabHijoF2").removeClass("hidden");
        $("#tab1").addClass("resp-tab-content-active");
        $("#tab1").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
    * Historial Laboral
    * Se utiliza para pasar al modulo Historia Familiar
    * Hace referencia al segundo submodulo (Exposiciona agentes) el boton (Siguiente)
    * Deshabilita todo el panel (tab2)
    * Habilita todo el panel (tab3)
    * Habilita las opciones de (Historia Familiar)
    */
    if (n == 9) {
        $("#lTab").removeClass("resp-tab-active");
        $("#lTabSub2").removeClass("resp-tab-active");
        $("#lTabSub2").removeClass("resp-tab-content-active");
        $("#tabHijoF2").addClass("hidden");
        $("#tab2").removeClass("resp-tab-content-active");
        $("#tab2").addClass("hidden");
        ////////////////////////////////////////////
        $("#hTab").addClass("resp-tab-active");
        $("#hTabSub").addClass("resp-tab-active");
        $("#lTabSub2").removeClass("resp-tab-active");
        $("#tabHijoHF1").addClass("resp-tab-content-active");
        $("#tabHijoHF1").removeClass("hidden");
        $("#tab3").addClass("resp-tab-content-active");
        $("#tab3").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
    * Historial Familiar
    * Hace referencia al icono principal del modulo 
    * Se asegura de que este activado el primer menu (Antecedentes familiares)
    * Habilita todo el panel (tab3)
    */
    if (n == 10) {
        $("#hTab").addClass("resp-tab-active");
        $("#hTabSub").addClass("resp-tab-active");
        $("#tabHijoHF1").addClass("resp-tab-content-active");
        $("#tabHijoHF1").removeClass("hidden");
        $("#tab3").addClass("resp-tab-content-active");
        $("#tab3").removeClass("hidden");
    }


    /*
    * Historial Laboral
    * Se utiliza para regresar a Historia Laboral
    * Hace referencia al primer submodulo (Antecedentes familiares) el boton (Anterior)
    * Deshabilita todo el panel (tab3)
    * Habilita todo el panel (tab2)
    * Habilita las opciones de (Historia Laboral)
    */
    if (n == 11) {
        $("#hTab").removeClass("resp-tab-active");
        $("#hTabSub").removeClass("resp-tab-active");
        $("#tabHijoHF1").removeClass("resp-tab-content-active");
        $("#tabHijoHF1").addClass("hidden");
        $("#tab3").removeClass("resp-tab-content-active");
        $("#tab3").addClass("hidden");
        ////////////////////////////////////////////
        $("#lTab").addClass("resp-tab-active");
        $("#lTabSub").removeClass("resp-tab-active");
        $("#tabHijoHL1").removeClass("resp-tab-content-active");
        $("#tabHijoHL1").addClass("hidden");
        $("#lTabSub2").addClass("resp-tab-active");
        $("#tabHijoHL2").addClass("resp-tab-content-active");
        $("#tabHijoHL2").removeClass("hidden");
        $("#tab2").addClass("resp-tab-content-active");
        $("#tab2").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
     * Historial Laboral
     * Se utiliza para pasar al modulo Historia personal
     * Hace referencia al primer submodulo (Antecedentes familiares) el boton (Anterior)
     * Deshabilita todo el panel (tab3)
     * Habilita todo el panel (tab4)
     * Habilita las opciones de (Historia personal)
     */
    if (n == 12) {
        $("#hTab").removeClass("resp-tab-active");
        $("#hTabSub").removeClass("resp-tab-active");
        $("#hTabSub").removeClass("resp-tab-content-active");
        $("#tabHijoHF1").addClass("hidden");
        $("#tab3").removeClass("resp-tab-content-active");
        $("#tab3").addClass("hidden");
        ////////////////////////////////////////////
        $("#pTab").addClass("resp-tab-active");
        $("#pTabSub").addClass("resp-tab-active");
        $("#pTabSub2").removeClass("resp-tab-active");
        $("#tabHijoHP1").addClass("resp-tab-content-active");
        $("#tabHijoHP1").removeClass("hidden");
        $("#tabHijoHP2").removeClass("resp-tab-content-active");
        $("#tabHijoHP2").addClass("hidden");
        $("#tab4").addClass("resp-tab-content-active");
        $("#tab4").removeClass("hidden");
        window.scrollTo(0, 0);
    }

 
    /*
   * Historial Personal
   * Hace referencia al icono principal del modulo 
   * Se asegura de que este activado el primer menu (Antecedentes Personales)
   * Habilita todo el panel (tab4)
   */
    if (n == 13) {
        $("#pTab").addClass("resp-tab-active");
        $("#pTabSub").addClass("resp-tab-active");
        $("#pTabSub2").removeClass("resp-tab-active");
        $("#tabHijoHP1").addClass("resp-tab-content-active");
        $("#tabHijoHP1").removeClass("hidden");
        $("#tabHijoHP2").removeClass("resp-tab-content-active");
        $("#tabHijoHP2").addClass("hidden");
        $("#tab4").addClass("resp-tab-content-active");
        $("#tab4").removeClass("hidden");
    }

    /*
    * Historial personal
    * Hace referencia al primer submodulo (Antecedentes personales )
    * Se asegura de que este activada las opciones y el panel de (Antecedentes personales)
    * Se asegura de que este desactivado el segundo submodulo (Datos clinicos)
    * Habilita todo el panel (tab4)
    * Tambien se utiliza para el boton (Anterior) que se encuentra en el submodulo
    * (Datos clinicos)
    */
    if (n == 14) {
        $("#pTabSub").addClass("resp-tab-active");
        $("#pTabSub2").removeClass("resp-tab-active");
        $("#tabHijoHP1").addClass("resp-tab-content-active");
        $("#tabHijoHP1").removeClass("hidden");
        $("#tabHijoHP2").removeClass("resp-tab-content-active");
        $("#tabHijoHP2").addClass("hidden");
        $("#tab4").addClass("resp-tab-content-active");
        $("#tab4").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
       * Historial personal
       * Hace referencia al segundo submodulo (Datos clinicos)
       * Se asegura de que este activada las opciones y el panel de (Datos clinicos)
       * Se asegura de que este desactivado el primer submodulo (Antecedentes personales)
       * Habilita todo el panel (tab4)
       * Tambien se utiliza para el boton (Siguiente) que se encuentra en el submodulo
       * (Antecedentes personales)
       */
    if (n == 15) {
        $("#pTabSub2").addClass("resp-tab-active");
        $("#pTabSub").removeClass("resp-tab-active");
        $("#tabHijoHP2").addClass("resp-tab-content-active");
        $("#tabHijoHP2").removeClass("hidden");
        $("#tabHijoHP1").removeClass("resp-tab-content-active");
        $("#tabHijoHP1").addClass("hidden");
        $("#tab4").addClass("resp-tab-content-active");
        $("#tab4").removeClass("hidden");
        window.scrollTo(0, 0);
    }
    /*
    * Historial Laboral
    * Se utiliza para regresar a Historia Familiar
    * Hace referencia al primer submodulo (Antecedentes Personales) el boton (Anterior)
    * Deshabilita todo el panel (tab4)
    * Habilita todo el panel (tab3)
    * Habilita las opciones de (Historia Familiar)
    */
    if (n == 16) {
        $("#pTab").removeClass("resp-tab-active");
        $("#pTabSub").removeClass("resp-tab-active");
        $("#tabHijoHP1").removeClass("resp-tab-content-active");
        $("#tabHijoHP1").addClass("hidden");
        $("#tab4").removeClass("resp-tab-content-active");
        $("#tab4").addClass("hidden");
        ////////////////////////////////////////////
        $("#hTab").addClass("resp-tab-active");
        $("#hTabSub").addClass("resp-tab-active");
        $("#tabHijoHF1").addClass("resp-tab-content-active");
        $("#tabHijoHF1").removeClass("hidden");
        $("#tab3").addClass("resp-tab-content-active");
        $("#tab3").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
   * Historial Laboral
   * Se utiliza para pasar al modulo Incapaciades
   * Hace referencia al segundo submodulo (Datos clinicos) el boton (Siguiente)
   * Deshabilita todo el panel (tab4)
   * Habilita todo el panel (tab5)
   * Habilita las opciones de (Incapaciades)
   */
    if (n == 17) {
        $("#pTab").removeClass("resp-tab-active");
        $("#pTabSub2").removeClass("resp-tab-active");
        $("#pTabSub2").removeClass("resp-tab-content-active");
        $("#tabHijoHP2").addClass("hidden");
        $("#tab4").removeClass("resp-tab-content-active");
        $("#tab4").addClass("hidden");
        ////////////////////////////////////////////
        $("#inTab").addClass("resp-tab-active");
        $("#inTabSub").addClass("resp-tab-active");
        $("#inTabSub2").removeClass("resp-tab-active");
        $("#tabHijoInca1").addClass("resp-tab-content-active");
        $("#tabHijoInca1").removeClass("hidden");
        $("#tab5").addClass("resp-tab-content-active");
        $("#tab5").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
      * Incapacidades
      * Hace referencia al icono principal del modulo 
      * Se asegura de que este activado el primer menu (Riesgo de trabajo)
      * Habilita todo el panel (tab5)
      */
    if (n == 18) {
        $("#inTab").addClass("resp-tab-active");
        $("#inTabSub").addClass("resp-tab-active");
        $("#inTabSub2").removeClass("resp-tab-active");
        $("#tabHijoInca1").addClass("resp-tab-content-active");
        $("#tabHijoInca1").removeClass("hidden");
        $("#tabHijoInca2").removeClass("resp-tab-content-active");
        $("#tabHijoInca2").addClass("hidden");
        $("#tab5").addClass("resp-tab-content-active");
        $("#tab5").removeClass("hidden");
    }

    /*
    * Incapacidades
    * Hace referencia al primer submodulo (Riesgo de trabajo )
    * Se asegura de que este activada las opciones y el panel de (Riesgo de trabajo)
    * Se asegura de que este desactivado el segundo submodulo (Enfermedad general)
    * Habilita todo el panel (tab5)
    * Tambien se utiliza para el boton (Anterior) que se encuentra en el submodulo
    * (Enfermedad general)
    */
    if (n == 19) {
        $("#inTabSub").addClass("resp-tab-active");
        $("#inTabSub2").removeClass("resp-tab-active");
        $("#tabHijoInca1").addClass("resp-tab-content-active");
        $("#tabHijoInca1").removeClass("hidden");
        $("#tabHijoInca2").removeClass("resp-tab-content-active");
        $("#tabHijoInca2").addClass("hidden");
        $("#tab5").addClass("resp-tab-content-active");
        $("#tab5").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
     * Incapacidades
     * Hace referencia al submodulo (Enfermedad general)
     * Se asegura de que este activada las opciones y el panel de (Enfermedad general)
     * Se asegura de que este desactivado el submodulo (Riesgo de trabajo)
     * Habilita todo el panel (tab5)
     * Tambien se utiliza para el boton (Siguiente) que se encuentra en el submodulo
     * (Riesgo de trabajo)
     */
    if (n == 20) {
        $("#inTabSub2").addClass("resp-tab-active");
        $("#inTabSub").removeClass("resp-tab-active");
        $("#tabHijoInca2").addClass("resp-tab-content-active");
        $("#tabHijoInca2").removeClass("hidden");
        $("#tabHijoInca1").removeClass("resp-tab-content-active");
        $("#tabHijoInca1").addClass("hidden");
        $("#tab5").addClass("resp-tab-content-active");
        $("#tab5").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
    * Incapacidades
    * Se utiliza para regresar a Historia Personal
    * Hace referencia al primer submodulo (Riesgo de trabjajo) el boton (Anterior)
    * Deshabilita todo el panel (tab5)
    * Habilita todo el panel (tab4)
    * Habilita las opciones de (Historia Personal)
    */
    if (n == 21) {
        $("#inTab").removeClass("resp-tab-active");
        $("#inTabSub").removeClass("resp-tab-active");
        $("#tabHijoInca1").removeClass("resp-tab-content-active");
        $("#tabHijoInca1").addClass("hidden");
        $("#tab5").removeClass("resp-tab-content-active");
        $("#tab5").addClass("hidden");
        ////////////////////////////////////////////
        $("#pTab").addClass("resp-tab-active");
        $("#pTabSub").removeClass("resp-tab-active");
        $("#pTabSub2").addClass("resp-tab-active");
        $("#tabHijoHP1").removeClass("resp-tab-content-active");
        $("#tabHijoHP1").addClass("hidden");
        $("#tabHijoHP2").addClass("resp-tab-content-active");
        $("#tabHijoHP2").removeClass("hidden");
        $("#tab4").addClass("resp-tab-content-active");
        $("#tab4").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
    * Incapacidades
    * Se utiliza para pasar a Signos y sintomas
    * Hace referencia al submodulo (Enfermedad general) el boton (Siguiente)
    * Deshabilita todo el panel (tab5)
    * Habilita todo el panel (tab6)
    * Habilita las opciones de (Se utiliza para pasar a Signos y sintomas)
    */
    if (n == 22) {
        $("#inTab").removeClass("resp-tab-active");
        $("#inTabSub2").removeClass("resp-tab-active");
        $("#inTabSub2").removeClass("resp-tab-content-active");
        $("#tabHijoInca2").addClass("hidden");
        $("#tab5").removeClass("resp-tab-content-active");
        $("#tab5").addClass("hidden");
        ////////////////////////////////////////////
        $("#sTab").addClass("resp-tab-active");
        $("#sTabSub").addClass("resp-tab-active");
        $("#tab6").addClass("resp-tab-content-active");
        $("#tab6").removeClass("hidden");
        window.scrollTo(0, 0);
    }


    /*
    * Signos y sintomas
    * Hace referencia al icono principal del modulo 
    * Se asegura de que este activado el primer menu (Enfermedad general)
    * Habilita todo el panel (tab6)
    */
    if (n == 23) {
        $("#sTab").addClass("resp-tab-active");
        $("#sTabSub").addClass("resp-tab-active");
        $("#tab6").addClass("resp-tab-content-active");
        $("#tab6").removeClass("hidden");
    }

  

    /*
   * Signos y sintomas
   * Se utiliza para regresar a Incapacidades
   * Hace referencia al submodulo (Enfermedad general) el boton (Anterior)
   * Deshabilita todo el panel (tab6)
   * Habilita todo el panel (tab5)
   * Habilita las opciones de Incapacidades)
   */
    if (n == 24) {
        $("#sTab").removeClass("resp-tab-active");
        $("#sTabSub").removeClass("resp-tab-active");
        $("#tab6").removeClass("resp-tab-content-active");
        $("#tab6").addClass("hidden");
        ////////////////////////////////////////////
        $("#inTab").addClass("resp-tab-active");
        $("#inTabSub").removeClass("resp-tab-active");
        $("#inTabSub2").addClass("resp-tab-active");
        $("#tabHijoInca1").removeClass("resp-tab-content-active");
        $("#tabHijoInca1").addClass("hidden");
        $("#tabHijoInca2").addClass("resp-tab-content-active");
        $("#tabHijoInca2").removeClass("hidden");
        $("#tab5").addClass("resp-tab-content-active");
        $("#tab5").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
    * Signos y sintomas
    * Se utiliza para pasar a Exploracion fisica
    * Hace referencia al submodulo (Exploracion) el boton (Siguiente)
    * Deshabilita todo el panel (tab6)
    * Habilita todo el panel (tab7)
    * Habilita las opciones deExploracion fisica)
    */
    if (n == 25) {
        $("#sTab").removeClass("resp-tab-active");
        $("#sTabSub").removeClass("resp-tab-active");
        $("#tab6").removeClass("resp-tab-content-active");
        $("#tab6").addClass("hidden");
        ////////////////////////////////////////////
        $("#fiTab").addClass("resp-tab-active");
        $("#fiTabSub").addClass("resp-tab-active");
        $("#tab7").addClass("resp-tab-content-active");
        $("#tab7").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
    * Exploracion fisica
    * Hace referencia al icono principal del modulo 
    * Se asegura de que este activado el primer menu (Exploracion)
    * Habilita todo el panel (tab7)
    */
    if (n == 26) {
        $("#fiTab").addClass("resp-tab-active");
        $("#fiTabSub").addClass("resp-tab-active");
        $("#tab7").addClass("resp-tab-content-active");
        $("#tab7").removeClass("hidden");
    }

   
   /* Exploracion fisica 
   * Se utiliza para regresar a Signos y sintomas
   * Hace referencia al submodulo (Exploracion) el boton (Anterior)
   * Deshabilita todo el panel (tab7)
   * Habilita todo el panel (tab6)
   * Habilita las opciones de Signos y sintomas)
   */
    if (n == 27) {
        $("#fiTab").removeClass("resp-tab-active");
        $("#fiTabSub").removeClass("resp-tab-active");
        $("#tab7").removeClass("resp-tab-content-active");
        $("#tab7").addClass("hidden");
        ////////////////////////////////////////////
        $("#sTab").addClass("resp-tab-active");
        $("#sTabSub").addClass("resp-tab-active");
        $("#tab6").addClass("resp-tab-content-active");
        $("#tab6").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /* Exploracion fisica 
   * Se utiliza para pasar a Auxiliares diagnosticos
   * Hace referencia al submodulo (Exploracion) el boton (Siguiente)
   * Deshabilita todo el panel (tab7)
   * Habilita todo el panel (tab8)
   * Habilita las opciones de  Auxiliares diagnosticos)
   */
    if (n == 28) {
        $("#fiTab").removeClass("resp-tab-active");
        $("#fiTabSub").removeClass("resp-tab-active");
        $("#tab7").removeClass("resp-tab-content-active");
        $("#tab7").addClass("hidden");
        ////////////////////////////////////////////
        $("#diTab").addClass("resp-tab-active");
        $("#diTabSub").addClass("resp-tab-active");
        $("#tabHijoAux1").addClass("resp-tab-content-active");
        $("#tabHijoAux1").removeClass("hidden");
        $("#tab8").addClass("resp-tab-content-active");
        $("#tab8").removeClass("hidden");
        window.scrollTo(0, 0);
    }


    /*
    * Auxiliares diagnosticos
    * Hace referencia al icono principal del modulo 
    * Se asegura de que este activado el primer menu (Exploracion)
    * Habilita todo el panel (tab7)
    */
    if (n == 29) {
        $("#diTab").addClass("resp-tab-active");
        $("#diTabSub").addClass("resp-tab-active");
        $("#diTabSub2").removeClass("resp-tab-active");
        $("#tabHijoAux1").addClass("resp-tab-content-active");
        $("#tabHijoAux1").removeClass("hidden");
        $("#tabHijoAux2").removeClass("resp-tab-content-active");
        $("#tabHijoAux2").addClass("hidden");
        $("#tab8").addClass("resp-tab-content-active");
        $("#tab8").removeClass("hidden");
    }

    /*
    * Auxiliares diagnostico
    * Hace referencia al primer submodulo (Gabinete)
    * Se asegura de que este activada las opciones y el panel de (Gabineteo)
    * Se asegura de que este desactivado el segundo submodulo (Laboratorio)
    * Habilita todo el panel (tab8)
    * Tambien se utiliza para el boton (Anterior) que se encuentra en el submodulo
    * (Laboratorio)
    */
    if (n == 30) {
        $("#diTabSub").addClass("resp-tab-active");
        $("#diTabSub2").removeClass("resp-tab-active");
        $("#tabHijoAux1").addClass("resp-tab-content-active");
        $("#tabHijoAux1").removeClass("hidden");
        $("#tabHijoAux2").removeClass("resp-tab-content-active");
        $("#tabHijoAux2").addClass("hidden");
        $("#tab8").addClass("resp-tab-content-active");
        $("#tab8").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
    * Auxiliares diagnostico
    * Hace referencia al submodulo (Laboratorio)
    * Se asegura de que este activada las opciones y el panel de (Laboratorio)
    * Se asegura de que este desactivado el submodulo (Gabinete)
    * Habilita todo el panel (tab8)
    * Tambien se utiliza para el boton (Siguiente) que se encuentra en el submodulo
    * (Gabinete)
    */
    if (n == 31) {
        $("#diTabSub2").addClass("resp-tab-active");
        $("#diTabSub").removeClass("resp-tab-active");
        $("#tabHijoAux2").addClass("resp-tab-content-active");
        $("#tabHijoAux2").removeClass("hidden");
        $("#tabHijoAux1").removeClass("resp-tab-content-active");
        $("#tabHijoAux1").addClass("hidden");
        $("#tab8").addClass("resp-tab-content-active");
        $("#tab8").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
    * Auxiliares diagnostico
    * Se utiliza para regresar a Exploracion fisica
    * Hace referencia al submodulo (Gabinete) boton (Anterior)
    * Deshabilita todo el panel (tab8)
    * Habilita todo el panel (tab7)
    */
    if (n == 32) {
        $("#diTab").removeClass("resp-tab-active");
        $("#diTabSub").removeClass("resp-tab-active");
        $("#tabHijoAux1").removeClass("resp-tab-content-active");
        $("#tabHijoAux1").addClass("hidden");
        $("#tab8").removeClass("resp-tab-content-active");
        $("#tab8").addClass("hidden");
        ////////////////////////////////////////////
        $("#fiTab").addClass("resp-tab-active");
        $("#fiTabSub").addClass("resp-tab-active");
        $("#tab7").addClass("resp-tab-content-active");
        $("#tab7").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
   * Auxiliares diagnostico
   * Se utiliza para pasar a Conclusiones
   * Hace referencia al submodulo (Laboratorio) boton (Siguiente)
   * Deshabilita todo el panel (tab8)
   * Habilita todo el panel (tab9)
   */
    if (n == 33) {
        $("#diTab").removeClass("resp-tab-active");
        $("#diTabSub2").removeClass("resp-tab-active");
        $("#tabHijoAux2").removeClass("resp-tab-content-active");
        $("#tabHijoAux2").addClass("hidden");
        $("#tab8").removeClass("resp-tab-content-active");
        $("#tab8").addClass("hidden");
        ////////////////////////////////////////////
        $("#coTab").addClass("resp-tab-active");
        $("#coTabSub").addClass("resp-tab-active");
        $("#tab9").addClass("resp-tab-content-active");
        $("#tab9").removeClass("hidden");
        window.scrollTo(0, 0);
    }



    /*
    * Conclusiones
    * Hace referencia al icono principal del modulo 
    * Se asegura de que este activado el primer menu (Conclusiones)
    * Habilita todo el panel (tab9)
    */
    if (n == 34) {
        $("#coTab").addClass("resp-tab-active");
        $("#coTabSub").addClass("resp-tab-active");
        $("#tab9").addClass("resp-tab-content-active");
        $("#tab9").removeClass("hidden");
    }

    /*
    * Conclusiones
    * Se utiliza para regresar a Auxiliares diagnostico
    * Hace referencia al boton (Anterior)
    * Deshabilita todo el panel (tab9)
    * Habilita todo el panel (tab8)
    */
    if (n == 35) {
        $("#coTab").removeClass("resp-tab-active");
        $("#coTabSub").removeClass("resp-tab-active");
        $("#tab9").removeClass("resp-tab-content-active");
        $("#tab9").addClass("hidden");
        ////////////////////////////////////////////
        $("#diTab").addClass("resp-tab-active");
        $("#diTabSub").removeClass("resp-tab-active");
        $("#diTabSub2").addClass("resp-tab-active");
        $("#tabHijoAux1").removeClass("resp-tab-content-active");
        $("#tabHijoAux1").addClass("hidden");
        $("#tabHijoAux2").addClass("resp-tab-content-active");
        $("#tabHijoAux2").removeClass("hidden");
        $("#tab8").addClass("resp-tab-content-active");
        $("#tab8").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
   * Conclusiones
   * Se utiliza para pasar  aResultados
   * Hace referencia al boton (Siguiente)
   * Deshabilita todo el panel (tab9)
   * Habilita todo el panel (tab10)
   */
    if (n == 36) {
        $("#coTab").removeClass("resp-tab-active");
        $("#coTabSub").removeClass("resp-tab-active");
        $("#tab9").removeClass("resp-tab-content-active");
        $("#tab9").addClass("hidden");
        ////////////////////////////////////////////
        $("#reTab").addClass("resp-tab-active");
        $("#reTabSub").addClass("resp-tab-active");
        $("#tab10").addClass("resp-tab-content-active");
        $("#tab10").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
   * Resultados
   * Hace referencia al icono principal del modulo 
   * Se asegura de que este activado el primer menu (Resultados)
   * Habilita todo el panel (tab10)
   */
    if (n == 37) {
        $("#reTab").addClass("resp-tab-active");
        $("#reTabSub").addClass("resp-tab-active");
        $("#tab10").addClass("resp-tab-content-active");
        $("#tab10").removeClass("hidden");
    }

    /*
     * Resultados
     * Se utiliza para regresar a Conclusiones
     * Hace referencia al boton (Anterior)
     * Deshabilita todo el panel (tab10)
     * Habilita todo el panel (tab9)
     */
    if (n == 38) {
        $("#reTab").removeClass("resp-tab-active");
        $("#reTabSub").removeClass("resp-tab-active");
        $("#tab10").removeClass("resp-tab-content-active");
        $("#tab10").addClass("hidden");
        ////////////////////////////////////////////
        $("#coTab").addClass("resp-tab-active");
        $("#coTabSub").addClass("resp-tab-active");
        $("#tab9").addClass("resp-tab-content-active");
        $("#tab9").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
     * Resultados
     * Se utiliza para pasar a Entrega de resultados
     * Hace referencia al boton (Siguiente)
     * Deshabilita todo el panel (tab10)
     * Habilita todo el panel (tab11)
     */
    if (n == 39) {
        $("#reTab").removeClass("resp-tab-active");
        $("#reTabSub").removeClass("resp-tab-active");
        $("#tab10").removeClass("resp-tab-content-active");
        $("#tab10").addClass("hidden");
        ////////////////////////////////////////////
        $("#enTab").addClass("resp-tab-active");
        $("#enTabSub").addClass("resp-tab-active");
        $("#tab11").addClass("resp-tab-content-active");
        $("#tab11").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
      * Entrega de resultados
      * Hace referencia al icono principal del modulo 
      * Se asegura de que este activado el primer menu (Entrega de resultados)
      * Habilita todo el panel (tab11)
      */
    if (n == 40) {
        $("#enTab").addClass("resp-tab-active");
        $("#enTabSub").addClass("resp-tab-active");
        $("#tab11").addClass("resp-tab-content-active");
        $("#tab11").removeClass("hidden");
    }

    /*
    * Entrega de resultados
    * Hace referencia al boton (Anterior)
    * Seutiliza para regresar a Resultados
    * Deshabilita todo el panel (tab11)
    * Habilita todo el panel (tab10)
    */
    if (n == 41) {
        $("#enTab").removeClass("resp-tab-active");
        $("#enTabSub").removeClass("resp-tab-active");
        $("#tab11").removeClass("resp-tab-content-active");
        $("#tab11").addClass("hidden");
        ////////////////////////////////////////////
        $("#reTab").addClass("resp-tab-active");
        $("#reTabSub").addClass("resp-tab-active");
        $("#tab10").addClass("resp-tab-content-active");
        $("#tab10").removeClass("hidden");
        window.scrollTo(0, 0);
    }

    /*
    * Guias medicas
    * Habilita todo el panel (tab12)
    */
    if (n == 42) {
        $("#giTab").addClass("resp-tab-active");
        $("#giTabSub").addClass("resp-tab-active");
        $("#tab12").addClass("resp-tab-content-active");
        $("#tab12").removeClass("hidden");
    }
}