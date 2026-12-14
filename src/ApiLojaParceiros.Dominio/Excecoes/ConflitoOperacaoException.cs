namespace ApiLojaParceiros.Dominio.Excecoes;

public class ConflitoOperacaoException : Exception
{
    public ConflitoOperacaoException(string mensagem)
        : base(mensagem)
    {
    }
}