Option Strict On

Module Module1

    Public flagRecibido As Boolean = False  'respuesta recibida
    Public flagEsperando As Boolean = False 'esperando respuesta

    Public RxBuff(9) As Byte        'buffer de recepcion

    Public Const HEADER1 As Byte = &HFF
    Public Const HEADER2 As Byte = &H55

    Public Sub Enviar(ByRef Matriz() As Byte, ByVal Elementos As Integer)
        Dim Enviar As String

        '------ envia e imprime en el textbox -----------
        'frmMain.txtComm.Text = frmMain.txtComm.Text & "Enviado ---> "
        Enviar = "Enviado ---> "

        For x As Integer = 0 To Elementos - 1 Step 1
            frmMain.Com.Write(Matriz, x, 1)
            'frmMain.txtComm.Text = frmMain.txtComm.Text & "0x" & Hex(Matriz(x)) & " "
            'frmMain.txtComm.AppendText("0x" & Hex(Matriz(x)) & " ")
            Enviar = Enviar & "0x" & Hex(Matriz(x)) & " "
        Next

        'frmMain.txtComm.Text = frmMain.txtComm.Text & vbCrLf
        frmMain.txtComm.Text = Enviar & vbCrLf & frmMain.txtComm.Text
        '------------------------------------------------
    End Sub

    Public Sub Analizar(ByVal Matriz() As Byte, ByRef frmMain As frmMain)
        Dim Data As Integer = Matriz(3)

    End Sub

    Public Sub Analizar2(ByVal Matriz() As Byte, ByRef frmMain As frmMain)
        Dim CadenaCorrecta As Boolean
        Dim Header As Integer   'int16
        Dim Lenght As Byte
        Dim Mode As Byte
        Dim Command As Integer  'int16
        Dim Checksum As Byte

        Header = (CInt(Matriz(0)) << 8) Or Matriz(1)    '0 y 1
        Lenght = Matriz(2)                              '2
        Mode = Matriz(3)                                '3
        Command = (CInt(Matriz(4)) << 8) Or Matriz(5)   '4 y 5
        'Command = Matriz(5)                         '4 y 5
        Checksum = Matriz(Lenght + 3)

        'comprueba que la cadena este correcta
        If Header = &HFF55 Then
            Dim Resta As Integer = &H100

            'calcula checksum
            For x As Byte = 2 To CByte(Lenght + 2)
                Resta = Resta - Matriz(x)
            Next

            Resta = Resta And &HFF  'checksum

            If Resta = Checksum Then
                CadenaCorrecta = True
            Else
                CadenaCorrecta = False
            End If
        End If

        If CadenaCorrecta = True Then

            Dim LenSong As Int32    'duracion en mS de la cancion
            Dim Elapsed As Int32    'tiempo transcurrido en mS

            LenSong = (CInt(Matriz(6)) << 24) Or (CInt(Matriz(7)) << 16) Or (CInt(Matriz(8)) << 8) Or Matriz(9)
            Elapsed = (CInt(Matriz(10)) << 24) Or (CInt(Matriz(11)) << 16) Or (CInt(Matriz(12)) << 8) Or Matriz(13)

        End If
    End Sub
End Module
