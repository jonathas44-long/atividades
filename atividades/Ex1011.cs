using System;

class Ex1011
{
    static void Main()
    {
        string mensagemCodificada = Console.ReadLine();
        string mensagemDecodificada = "";

        for (int i = 0; i < mensagemCodificada.Length; i++)
        {
            if (mensagemCodificada[i] == 'p' && i + 1 < mensagemCodificada.Length)
            {
                mensagemDecodificada += mensagemCodificada[i + 1];
                i++; // Pula a letra após o 'p'
            }
            else
            {
                mensagemDecodificada += mensagemCodificada[i];
            }
        }

        Console.WriteLine(mensagemDecodificada);
    }
}