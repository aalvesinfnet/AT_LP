namespace AgenciaTurismoParte1.Services;

public class RegistroOperacoes
{
    private readonly string _caminho;
    private readonly object _controle = new();
    private readonly List<string> _mensagens = [];
    private readonly Action<string> _registrar;

    public RegistroOperacoes(IWebHostEnvironment ambiente)
    {
        _caminho = Path.Combine(ambiente.ContentRootPath, "App_Data", "reservas.log");
        _registrar = LogToConsole;
        _registrar += LogToFile;
        _registrar += LogToMemory;
    }

    public void Registrar(string mensagem) => _registrar(mensagem);

    public IReadOnlyList<string> ConsultarMemoria()
    {
        lock (_controle)
        {
            return _mensagens.ToArray();
        }
    }

    public void LogToConsole(string mensagem) => Console.WriteLine(mensagem);

    private void LogToFile(string mensagem)
    {
        lock (_controle)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_caminho)!);
                File.AppendAllLines(_caminho, [mensagem]);
            }
            catch (IOException erro)
            {
                Console.Error.WriteLine($"Falha ao gravar log: {erro.Message}");
            }
            catch (UnauthorizedAccessException erro)
            {
                Console.Error.WriteLine($"Falha ao gravar log: {erro.Message}");
            }
        }
    }

    private void LogToMemory(string mensagem)
    {
        lock (_controle)
        {
            _mensagens.Add(mensagem);
        }
    }
}
