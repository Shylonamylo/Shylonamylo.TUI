using TUI_Lib;
using TUI_Lib.Elements;

namespace TUI_test_1.Examples;

public class DynamicElementsExample
{
    private readonly TUI _ui = new();

    public void Run()
    {
        StackPanel mainPanel = new StackPanel();
        StackPanel listPanel = new StackPanel();

        TextBox input = new TextBox();
        Button addButton = new Button { Label = "Добавить элемент" };

        addButton.OnClick += () =>
        {
            if (!string.IsNullOrWhiteSpace(input.Text))
            {
                Button button = new Button { Label = $"> {input.Text}" };
                button.OnClick += () => {listPanel.RemoveElement(button);};
                listPanel.AddElement(button);
                input.Text = "";
            }
        };

        mainPanel.AddElement(input);
        mainPanel.AddElement(addButton);
        
        mainPanel.AddElement(listPanel);

        _ui.AddElement(mainPanel);
        _ui.Run();
    }
}