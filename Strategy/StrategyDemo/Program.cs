using System.Text;

namespace StrategyDemo;

public enum OutputFormat
{
    Markdown,
    Html
}

public interface IListStrategy
{
    void Start(StringBuilder builder);
    void End(StringBuilder builder);
    void AddListItem(StringBuilder builder, string item);
}

public class HtmlListStrategy : IListStrategy
{
    public void Start(StringBuilder builder)
    {
        builder.AppendLine("<ul>");
    }

    public void End(StringBuilder builder)
    {
        builder.AppendLine("</ul>");
    }

    public void AddListItem(StringBuilder builder, string item)
    {
        builder.AppendLine($"  <li>{item}</li>");
    }
}

public class MarkdownListStrategy : IListStrategy
{
    public void Start(StringBuilder builder)
    {
    }

    public void End(StringBuilder builder)
    {
    }

    public void AddListItem(StringBuilder builder, string item)
    {
        builder.AppendLine($" * {item}");
    }
}

public class TextProcessor
{
    private StringBuilder builder = new();
    private IListStrategy _listStrategy;

    public void SetOutputFormat(OutputFormat format)
    {
        switch (format)
        {
            case OutputFormat.Markdown:
                _listStrategy = new MarkdownListStrategy();
                break;
            case OutputFormat.Html:
                _listStrategy = new HtmlListStrategy();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(format), format, null);
        }
    }

    public void AppendList(IEnumerable<string> items)
    {
        _listStrategy.Start(builder);

        foreach (var item in items)
        {
            _listStrategy.AddListItem(builder, item);
        }
        
        _listStrategy.End(builder);
    }

    public StringBuilder Clear()
    {
        return builder.Clear();
    }

    public override string ToString()
    {
        return builder.ToString();
    }
}

public class TextProcessor<LS> where LS : IListStrategy, new()
{
    private StringBuilder sb = new();
    private IListStrategy _listStrategy = new LS();

    public void AppendList(IEnumerable<string> items)
    {
        _listStrategy.Start(sb);

        foreach (var item in items)
        {
            _listStrategy.AddListItem(sb, item);
        }
        
        _listStrategy.End(sb);
    }
    
    public StringBuilder Clear()
    {
        return sb.Clear();
    }

    public override string ToString()
    {
        return sb.ToString();
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Can change the Strategy at runtime
        var tp = new TextProcessor();
        tp.SetOutputFormat(OutputFormat.Markdown);
        tp.AppendList(["foo", "bar", "baz"]);
        Console.WriteLine(tp);

        tp.Clear();
        tp.SetOutputFormat(OutputFormat.Html);
        tp.AppendList(["foo", "bar", "baz"]);
        Console.WriteLine(tp);

        // Passing the strategy as generic, and we cant change the type of the TextProcessor
        // Cannot change it at runtime, "STATIC"
        var mdTp = new TextProcessor<MarkdownListStrategy>();
        // TextProcessor<IListStrategy> mdTp = new TextProcessor<MarkdownListStrategy>();
        // NOT allowed, cuz violating the constraint of default constructor
        
        mdTp.AppendList(["foo2", "bar2", "baz2"]);
        Console.WriteLine(mdTp);
        
        // mdTp = new TextProcessor<HtmlListStrategy>(); // NOT allowed, because already assigned to strategy
        
        var htmlTp = new TextProcessor<HtmlListStrategy>();
        htmlTp.AppendList(["foo2", "bar2", "baz2"]);
        Console.WriteLine(htmlTp);

        
    }
}