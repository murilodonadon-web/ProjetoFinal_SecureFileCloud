using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class ArquivoController : ControllerBase
{
    private readonly ArquivoService _service;
    private readonly ILogger<ArquivoController> _logger;

    public ArquivoController(ArquivoService service, ILogger<ArquivoController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // upload
    [HttpPost("enviar")]
    [ValidadorDeChave]
    public async Task<IActionResult> Upload(IFormFile arquivo)
    {
        if (arquivo == null || arquivo.Length == 0)
            return BadRequest("Arquivo não selecionado.");

        // registro no logger
        _logger.LogInformation("Upload iniciado para o arquivo: {NomeArquivo} com tamanho de {Tamanho} bytes.", 
            arquivo.FileName, arquivo.Length);

        await _service.EnviarAsync(arquivo);
        
        return Ok($"Arquivo '{arquivo.FileName}' enviado com sucesso!");
    }

    [HttpGet("ListarTodos")]
    public ActionResult<List<Arquivo>> ListarTodos()
    {
        return Ok(_service.ListarTodos());
    }

    [HttpGet("BuscarPorNome/{nome}")]
    public ActionResult<Arquivo> BuscarPorNome(string nome)
    {
        var arquivo = _service.BuscarPorNome(nome);
        if (arquivo == null)
            return BadRequest("Arquivo não localizado");

        return Ok(arquivo);
    }

    [HttpGet("BaixarPorNome/{nome}")]
    [ValidadorDeChave]
    public async Task<ActionResult> BaixarPorNome(string nome)
    {
        if (!_service.ListaArquivos.TryGetValue(nome, out var arquivo))
        {
            _logger.LogWarning("Falha no download: Arquivo '{Nome}' não localizado na base de dados.", nome);
            return BadRequest("Arquivo não localizado na base de dados");
        }
        
        var caminhoArquivo = Path.Combine(_service._caminhoStorage, arquivo.NomeNoDisco);

        // Verifica se o arquivo existe na pasta
        if (!System.IO.File.Exists(caminhoArquivo))
        {
            _logger.LogError("Falha crítica: Arquivo físico '{Nome}' não localizado no disco em '{Caminho}'.", nome, caminhoArquivo);
            return BadRequest("Arquivo físico não localizado no disco");
        }

        var bytes = await System.IO.File.ReadAllBytesAsync(caminhoArquivo);

        return File(bytes, "application/octet-stream", nome);
    }

    [HttpGet("BaixarPorID/{id:guid}")]
    [ValidadorDeChave]
    public async Task<ActionResult> BaixarPorID(Guid id)
    {
        var arquivo = _service.ListaArquivos.Values
            .FirstOrDefault(c => c.ID.ToString().Equals(id.ToString(), StringComparison.OrdinalIgnoreCase));
        if (arquivo == null)
        {
            _logger.LogWarning("Falha no download: Arquivo com ID '{Id}' não localizado na base de dados.", id);
            return BadRequest("Arquivo não localizado na base de dados");
        }
        
        var caminhoArquivo = Path.Combine(_service._caminhoStorage, arquivo.NomeNoDisco);
        if (!System.IO.File.Exists(caminhoArquivo))
        {
            _logger.LogError("Falha crítica: Arquivo físico com ID '{Id}' (Nome: {Nome}) não localizado no disco.", id, arquivo.NomeOriginal);
            return BadRequest("Arquivo físico não localizado no disco");
        }

        var bytes = await System.IO.File.ReadAllBytesAsync(caminhoArquivo);

        return File(bytes, "application/octet-stream", arquivo.NomeOriginal);
    }
}
