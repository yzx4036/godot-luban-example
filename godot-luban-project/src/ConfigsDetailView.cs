using System.Text;
using Godot;

namespace Game;

public partial class ConfigsDetailView : Node 
{
    [Export]
    private Label _info1;

    [Export]
    private Label _info2;

    public override void _Ready() 
    {
        var gameMain = GetNode<GameMain>("/root/GameMain");

        var sb = new StringBuilder("基础示例表中所有记录：\n");
        foreach (var it in gameMain.Tables.TbExampleBasic.DataList) 
        {
            sb.AppendLine(string.Format("{0} {1} {2}", it.Id, it.Name, it.Type));
        }

        sb.AppendLine("\n根据id获取基础示例表中单条记录：");
        var item = gameMain.Tables.TbExampleBasic.GetOrDefault(1001);
	    sb.AppendLine(string.Format("{0} {1} {2}", item.Id, item.Name, item.Type));

        _info1.Text = sb.ToString();
    }

}
