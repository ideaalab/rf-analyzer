void ShowBIN(int32 val, int8 num, int8 space, short head);	//envia por puerto serie un valor en formato binario
void ShowTRIN(int32 val, int8 num, int8 space, short head);	//envia por puerto serie un valor en formato trinario
void DecodeData(void);					//decodifica los datos y los convierte en comandos
//void SimularPulsacion(void);			//simula una pulsacion y el timer2 cuenta el tiempo que se mantiene pulsado
//void ActivarPulsadorTimeOut(void);	//reinicia contador para el timeout de los pulsadores
void AnalizarChar(void);
void LeerMem(void);

void config(void){
	setup_wdt(WDT_OFF);						//configuracion wdt
	//setup_timer_0(T0_INTERNAL|T0_DIV_128);	//overflow cada 1.024mS
	//setup_timer_1(T1_INTERNAL|T1_DIV_BY_8);	//usado para RF
	setup_timer_2(T2_DIV_BY_4,255,2);		//
	setup_dac(DAC_OFF);						//configura DAC
	setup_adc(ADC_OFF);						//configura ADC
	setup_ccp1(CCP_OFF);
	setup_spi(FALSE);						//configura SPI
	setup_comparator(NC_NC);				//comparador apagado
	setup_vref(FALSE);						//no se usa voltaje de referencia
	setup_uart(TRUE);
	
	enable_interrupts(INT_TIMER2);	//se encarga de los time out de pulsacion y respuesta COM
	enable_interrupts(INT_RDA);

	setup_oscillator(OSC_8MHZ|OSC_PLL_ON);	//configura oscilador interno
	port_a_pullups(PULL_UP_A);
	set_tris_a(TRIS_A);
	
	LED = APAGADO;
	
	enable_interrupts(GLOBAL);
}

short RxCompleto(void){
	//static short flagHeaderOK = false;
	//static char RxBuffLen;
	
	/*if(flagHeaderOK == TRUE){				//ya recibio el header
		RxBuff[RxBuffLen] = ComRecibido;	//coloca byte recibido en el siguiente espacio del buffer

		if(RxBuffLen == (TX_BUFF_LEN-1)){		//si el byte recibido es el ultimo
			//resetea la recepcion
			RxBuffLen = 0;
			flagHeaderOK = FALSE;
			
			return TRUE;	//indicamos que tenemos la cadena completa
		}
		else{
			RxBuffLen++;		//suma una posicion a la recepcion
		}
	}
	else{
		if((ComAnterior == 0xFF) && (ComRecibido == 0x55)){
			flagHeaderOK = True;
			RxBuff[0] = 0xFF;			//coloca el header en las dos primeras...
			RxBuff[1] = 0x55;			//...posiciones del buffer
			RxBuffLen = 2;
		}
	}*/
	
	if((RxBuff[0] == 0xFF) && (RxBuff[1] == 0x55)){
		return TRUE;
	}
	else{
		return FALSE;
	}
}

void EnviarRF(void){
	int PulseDuration, NumPulses;
	
	LED = TRUE;
	
	ApagarRF();
	
	Transmision.Bytes.Hi = RxBuff[2];
	Transmision.Bytes.Mi = RxBuff[3];
	Transmision.Bytes.Lo = RxBuff[4];
	
	PulseDuration = RxBuff[5];
	NumPulses = RxBuff[6];
	
	if(PulseDuration == 16){
		TX_16mS(Transmision, NumPulses);
	}
	else if(PulseDuration == 32){
		TX_32mS(Transmision, NumPulses);
	}
	
	/*for(int x = 0; x < TX_BUFF_LEN-1; x++){
		RxBuff[x] = 0;
	}*/
	
	EncenderRF();
	
	LED = FALSE;
}