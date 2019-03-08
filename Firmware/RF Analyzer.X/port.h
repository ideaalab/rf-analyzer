/* 
 * File:   port.h
 * Author: Martin
 *
 * Created on 5 de marzo de 2019, 17:11
 */

#ifndef PORT_H
#define	PORT_H

#use fast_io(a)

#byte PORTA	= getenv("SFR:PORTA")

#define TRIS_A		0b11001110
#define PULL_UP_A	0b00001000

#define TX_TTL	PIN_A0
#define RX_TTL	PIN_A1
#bit RX_RF		= PORTA.2
//#bit MCLR		= PORTA.3
#bit RF_TX		= PORTA.4//PIN_A4
#bit LED		= PORTA.5

#endif	/* PORT_H */

