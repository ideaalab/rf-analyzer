/* 
 * File:   project.h
 * Author: Martin
 *
 * Created on 5 de marzo de 2019, 17:09
 */

#ifndef PROJECT_H
#define	PROJECT_H

#include <12F1840.h>

#include "fuses.h"
#include "port.h"

#use delay(clock=32000000)

//#define RF_RX_TIMER0		//para que cuente con el timer0
//#define RF_RX_COUNT_TIME	//para que muestre la duracion de la trama de datos

//constantes
#define HEADER1			0xFF
#define HEADER2			0x55

#define ENCENDIDO		TRUE
#define APAGADO			FALSE

#define TX_BUFF_LEN		7

//config comunicacion
//#use rs232(baud=19200, UART1)
#use rs232(baud=250000, UART1)

short flagRecepcionOK = FALSE;
long VueltasTimer2 = 0;
int32 TiempoEntreRecepciones = 0;
char RxBuff[TX_BUFF_LEN];

#include "rf_library/rf_remotes.h"
#include "rf_library/rf_rx.c"
#include "rf_library/rf_tx.c"

rfRemote RecibAnteriorAnterior;
rfRemote RecibAnterior;	//direccion rf recibida
rfRemote Recibido;	//direccion rf recibida
rfRemote Transmision;	//direccion RF a enviar

#include "funciones.c"
#include "interrupts.c"

#endif	/* PROJECT_H */

