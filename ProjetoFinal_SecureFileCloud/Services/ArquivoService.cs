public class ArquivoService
{
    private readonly AppDbContext _context = new AppDbContext();
    internal Dictionary<string, Arquivo> ListaArquivos = new Dictionary<string, Arquivo>();
    internal readonly string _caminhoStorage = Path.Combine(Directory.GetCurrentDirectory(), "Storage");

    public ArquivoService()
    {
        if (!Directory.Exists(_caminhoStorage))
        {
            Directory.CreateDirectory(_caminhoStorage);
        }
        if (ListaArquivos.Count == 0)
        {
            foreach(var arquivo in _context.Arquivos)
            {
                ListaArquivos.Add(arquivo.NomeOriginal, arquivo);
            }
        }
    }

    public async Task EnviarAsync(IFormFile arquivo)
    {
        var extensao = Path.GetExtension(arquivo.FileName.ToString());
        var guidUnico = Guid.NewGuid();
        var nomeNoDisco = $"{guidUnico}{extensao}";
        
        // Monta o caminho completo
        var caminhoCompleto = Path.Combine(_caminhoStorage, nomeNoDisco);

        // Cria o arquivo no disco
        using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
        {
            await arquivo.CopyToAsync(stream);
        }

        // Salva os dados do arquivo para consulta
        var arquivoSalvo = new Arquivo(arquivo.FileName, nomeNoDisco, arquivo.Length);

        ListaArquivos.Add(arquivoSalvo.NomeOriginal, arquivoSalvo);
        await _context.Arquivos.AddAsync(arquivoSalvo);
        await _context.SaveChangesAsync();
    }

    public List<ArquivoDto> ListarTodos()
    {
        List<Arquivo> lista = ListaArquivos.Values.ToList();
        var listaDto = new List<ArquivoDto>();
        foreach(var arquivo in lista)
        {
            listaDto.Add(new ArquivoDto(arquivo));
        }
        return listaDto;
    }

    public ArquivoDto? BuscarPorNome(string nome)
    {
        // Tenta encontrar o arquivo no dicionário pela chave
        if (ListaArquivos.TryGetValue(nome, out var arquivo))
        {
            return new ArquivoDto(arquivo);
        }

        return null;
    }
}