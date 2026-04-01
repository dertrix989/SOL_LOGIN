namespace LIB_BDD_LOGIN_JSON;

public class COMPTE
{
    public Guid Id{ get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Salt { get; set; }
    //...................

    public int Role { get; set; }
    //---------------------------------

    public COMPTE_DTO To_Dto()
    {
        return new COMPTE_DTO() { Id = this.Id, Username = this.Username, Role = this.Role };
    }

}
