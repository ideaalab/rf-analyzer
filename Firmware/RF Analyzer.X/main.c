#include "project.h"

void main() {
	config();

	EncenderRF();		//inicializo RF IN
	
	/*int PulseDuration;
	int16 uSec;
	
	PulseDuration = 16;
	uSec = PulseDuration * (1000.0 / 128);
	
	Transmision.Bytes.Hi = 0x55;
	Transmision.Bytes.Mi = 0x55;
	Transmision.Bytes.Lo = 0x55;
	ApagarRF();*/

	do{
		//TX_32mS(Transmision);
		
		if(DataReady() == TRUE){	//comprueba si la trama esta completa
			TiempoEntreRecepciones = TiempoEntreRecepciones + get_timer2();
			
			//RecibAnterior.Completo = Recibido.Completo;
			Recibido.Completo = rfBuffer.Completo;
				
			//if(RecibAnterior.Completo == Recibido.Completo){
				LED = ENCENDIDO;
				ApagarRF();
				
				//envio comienzo de cadena
				putc(0xFF);
				putc(0x55);
				
				//envio recibido por RF
				putc(Recibido.Bytes.Hi);	//btn
				putc(Recibido.Bytes.Mi);	//addr hi
				putc(Recibido.Bytes.Lo);	//addr lo
				
				//envio duracion de los pulsos
				putc(TotalTime>>24);	//hi
				putc(TotalTime>>16);	//mi hi
				putc(TotalTime>>8);		//mi lo
				putc(TotalTime);		//lo
				
				//envio tiempo entre recepciones
				putc(TiempoEntreRecepciones>>24);	//hi
				putc(TiempoEntreRecepciones>>16);	//mi hi
				putc(TiempoEntreRecepciones>>8);	//mi lo
				putc(TiempoEntreRecepciones);		//lo
				
				TiempoEntreRecepciones = 0;
				set_timer2(0);
				
				EncenderRF();
				LED = APAGADO;
			//}
		}
		
		
		if(flagRecepcionOK == TRUE){
			flagRecepcionOK = FALSE;
			EnviarRF();
		}
		
		/*if(flagCaracterRecibido == TRUE){
			flagCaracterRecibido = FALSE;
			if(RxCompleto() == TRUE){
				EnviarRF();
			}
		}*/
	}while(TRUE);
}