using CEConsole;

using var repository = AppContextInitializer.CreateRepository();
new Menu(repository).Run();
