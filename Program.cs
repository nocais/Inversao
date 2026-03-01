using Inversao;

INotificador emailNotificador = new NotificadorEmail();
ContaService contaServiceEmail = new ContaService(emailNotificador);
contaServiceEmail.CriarConta("Fernando", "fernando@exemplo.com");

INotificador smsNotificador = new NotificadorSMS();
ContaService contaServiceSms = new ContaService(smsNotificador);
contaServiceSms.CriarConta("Alice", "alice@exemplo.com");

Console.ReadLine();
