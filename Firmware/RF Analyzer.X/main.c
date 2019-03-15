#include "project.h"

void main() {
	config();

	EncenderRF();		//inicializo RF IN

	do{
		
		if(DataReady() == TRUE){	//comprueba si la trama esta completa
			TiempoEntreRecepciones = (256 * VueltasTimer2) + get_timer2();
			
			RecibAnteriorAnterior.Completo = RecibAnterior.Completo;
			RecibAnterior.Completo = Recibido.Completo;
			Recibido.Completo = rfBuffer.Completo;
				
			if((RecibAnteriorAnterior.Completo == RecibAnterior.Completo) && (RecibAnterior.Completo == Recibido.Completo)){
				RF2TTL();
			}
		}
		
		
		if(flagRecepcionOK == TRUE){
			flagRecepcionOK = FALSE;
			TTL2RF();
		}
	}while(TRUE);
}