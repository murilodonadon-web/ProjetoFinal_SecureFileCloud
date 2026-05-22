using System.ComponentModel.DataAnnotations;

public class Arquivo
{
    [Key]
    public Guid ID { get; set; }
    public string NomeOriginal { get; set; } = string.Empty;
    public string NomeNoDisco { get; set; } = string.Empty;
    public DateTime DataUpload { get; set; }
    public long TamanhoBytes { get; set; }

    protected Arquivo() { } 
    public Arquivo(string nome, string nomeDisco, long tamanho)
    {
        ID = Guid.NewGuid();
        NomeOriginal = nome;
        NomeNoDisco = nomeDisco;
        DataUpload = DateTime.Now;
        TamanhoBytes = tamanho;
    }

}