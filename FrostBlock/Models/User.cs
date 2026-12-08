
namespace FrostBlock.Models;
public class User
{

    public int Id {get;set;}
    public string Nome{get;set;} = string.Empty; // ** Significa que a string está vazia  inicializa sem estar null

    public DateOnly DataNascimento{get;set;}
    public string Email {get;set;} = string.Empty;

    //*? Senha Criptografada(HASH) - nunca texto Puro
    public  string PasswordHash {get;set;} = string.Empty;

    //DATA E HORA Em que o usuário foi Cadastrado
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
    
}