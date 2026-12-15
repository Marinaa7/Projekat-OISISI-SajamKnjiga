namespace BookFair.WpfClient.Views;

public interface IEntityView
{
    void ShowAddDialog();
    void ShowEditDialog();
    void DeleteSelected();
}