using System.Runtime.ConstrainedExecution;

public class ArquivoDto
{
    public Guid ID { get; set; }
    public string NomeOriginal { get; set; } = string.Empty;
    
    // ocultado nome no disco

    public DateTime DataUpload { get; set; }
    public long TamanhoBytes { get; set; }

    public ArquivoDto(Arquivo arquivo)
    {
        ID = arquivo.ID;
        NomeOriginal = arquivo.NomeOriginal;
        DataUpload = arquivo.DataUpload;
        TamanhoBytes = arquivo.TamanhoBytes;
    }
}