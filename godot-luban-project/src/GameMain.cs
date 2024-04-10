using System.Text.Json;
using cfg;
using Godot;
using Luban;

namespace Game;

public partial class GameMain : Node
{
    private const string ConfigFilePath = "res://assets/configs/tables/";

    public Tables Tables { get; private set; }
    private readonly ByteBuf _byteBuf = new ByteBuf();

    public override void _Ready()
    {
        // 使用 -c cs-dotnet-json^ -d json 导出时
        // Tables = new Tables(LoadJson);
        // 使用-c cs-bin^ -d bin 导出时
        Tables = new Tables(LoadByteBuf);
        DebugPrintConfig();
    }

    private JsonElement LoadJson(string name)
    {
        var file = FileAccess.Open($"{ConfigFilePath}/{name}.json", FileAccess.ModeFlags.Read);
        var text = file.GetAsText();
        file.Close();
        var jsonDocument = JsonDocument.Parse(text);
        return jsonDocument.RootElement;
    }

    private ByteBuf LoadByteBuf(string name)
    {
        var bytes = FileAccess.GetFileAsBytes($"{ConfigFilePath}/{name}.bytes");
        _byteBuf.Replace(bytes);
        return _byteBuf;
    }

    // 调试打印配置表内容
    private void DebugPrintConfig()
    {
        // Tables.TbExampleBasic 对应配置表 ExampleBasic
        var item = Tables.TbExampleBasic.GetOrDefault(1001);
        // 通过id获取记录
        GD.Print(string.Format("{0} {1} {2}", item.Id, item.Name, item.Type));
        // 获取所有记录
        var dataList = Tables.TbExampleBasic.DataList;
        for (int i = 0; i < dataList.Count; i++)
        {
            GD.Print(string.Format("{0} {1} {2}", dataList[i].Id, dataList[i].Name, dataList[i].Type));
        }
    }
}
