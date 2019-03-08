#include "project.h"

void main() {
	config();

	EncenderRF();		//inicializo RF IN
	
	/*
	Transmision.Bytes.Hi = 0x55;
	Transmision.Bytes.Mi = 0x55;
	Transmision.Bytes.Lo = 0x55;
	ApagarRF();
	*/

	do{
		//TX_16mS(Transmision, 10);
		
		if(DataReady() == TRUE){	//comprueba si la trama esta completa
			TiempoEntreRecepciones = TiempoEntreRecepciones + get_timer2();
			
			//RecibAnterior.Completo = Recibido.Completo;
			Recibido.Completo = rfBuffer.Completo;
				
			//if(RecibAnterior.Completo == Recibido.Completo){
				RF2TTL();
			//}
		}
		
		
		if(flagRecepcionOK == TRUE){
			flagRecepcionOK = FALSE;
			TTL2RF();
		}
	}while(TRUE);
}