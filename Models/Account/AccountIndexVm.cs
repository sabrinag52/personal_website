namespace personal_website.Models.Account
{
    public class AccountPageVm
    {
        public string ActiveTab { get; set; } = "login"; 
        public LoginVm Login { get; set; } = new();
        public RegisterVm Register { get; set; } = new();
    }
}
