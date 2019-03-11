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

//#define RF_TIMER0			//para que cuente con el timer0
#define RF_RX_COUNT_TIME	//para que muestre la duracion de la trama de datos

//constantes
#define ENCENDIDO		TRUE
#define APAGADO			FALSE

#define TX_BUFF_LEN		7

//config comunicacion
//#use rs232(baud=19200, UART1)
#use rs232(baud=115200, UART1)

#priority ext,timer1

short flagCaracterRecibido = FALSE;	//indica si se recibio un caracter por el puerto serial
short flagRecepcionOK = FALSE;
//char RcvChar = 0;
char ComAnterior = 0;
char ComRecibido = 0;
int32 TiempoEntreRecepciones = 0;
char RxBuff[TX_BUFF_LEN];

#include "rf_library/rf_remotes.h"
#include "rf_library/rf_rx.c"
#include "rf_library/rf_tx.c"

//rfRemote RecibAnterior;	//direccion rf recibida
rfRemote Recibido;	//direccion rf recibida
rfRemote Transmision;	//direccion RF a enviar

#include "funciones.c"
#include "interrupts.c"

#endif	/* PROJECT_H */

