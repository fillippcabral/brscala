namespace Branef.BRPlantao.Jobs.Jobs.Interfaces;

public interface IJobDefinition
{
    string Name { get; }
    string Cron { get; }
    Task ExecuteAsync();
}
