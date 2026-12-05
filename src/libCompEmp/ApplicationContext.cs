using System.Collections.ObjectModel;

namespace libCompEmp;

/// <summary>In-memory application state shared by the repository.</summary>
public sealed class ApplicationContext : IDisposable
{
    private bool _disposed;

    public ObservableCollection<Company> Companies { get; }

    public ApplicationContext()
    {
        Companies = new ObservableCollection<Company>();
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
