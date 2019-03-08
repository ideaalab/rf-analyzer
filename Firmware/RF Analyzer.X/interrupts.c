#int_RDA
void UartInt(void){
	while(kbhit()){			//si hay algo pendiente de recibir

		for(byte x = 0; x < TX_BUFF_LEN -1; x++){
			RxBuff[x] = RxBuff[x+1];
		}
		RxBuff[TX_BUFF_LEN-1] = getc();	//lo descargo
		//putc(RxBuff[TX_BUFF_LEN-1]);
		
		if((RxBuff[0] == 0xFF) && (RxBuff[1] == 0x55)){
			flagRecepcionOK = TRUE;
		}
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
