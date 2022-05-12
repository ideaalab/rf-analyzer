#int_RDA
void UartInt(void){
	while(kbhit()){			//si hay algo pendiente de recibir

		for(byte x = 0; x < RX_BUFF_LEN -1; x++){
			RxBuff[x] = RxBuff[x+1];
		}
		RxBuff[RX_BUFF_LEN-1] = getc();	//lo descargo
		//putc(RxBuff[RX_BUFF_LEN-1]);
		
		if((RxBuff[0] == HEADER1) && (RxBuff[1] == HEADER2)){
			flagRecepcionOK = TRUE;
		}
	}
}

#int_TIMER2
void timer2_isr(void){
	VueltasTimer2++;
}
