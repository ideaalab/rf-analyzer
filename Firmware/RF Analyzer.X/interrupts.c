#int_RDA
void UartInt(void){
	while(kbhit()){			//si hay algo pendiente de recibir
		/*ComAnterior = ComRecibido;
		ComRecibido = getc();	//lo descargo
		flagCaracterRecibido = TRUE;*/
		for(byte x = 0; x < TX_BUFF_LEN -1; x++){
			RxBuff[x] = RxBuff[x+1];
		}
		RxBuff[TX_BUFF_LEN-1] = getc();	//lo descargo
		
		if((RxBuff[0] == 0xFF) && (RxBuff[1] == 0x55)){
			flagRecepcionOK = TRUE;
		}

		//flagCaracterRecibido = TRUE;
	}
}

/*#int_TIMER0
void timer0_isr(void){


}

#int_TIMER1
void timer1_isr(void){
	
}
*/
#int_TIMER2
void timer2_isr(void){
	TiempoEntreRecepciones = TiempoEntreRecepciones + 256;
}
