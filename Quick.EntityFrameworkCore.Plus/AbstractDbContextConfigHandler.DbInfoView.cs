using System.ComponentModel;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Quick.Fields;

namespace Quick.EntityFrameworkCore.Plus;

public partial class AbstractDbContextConfigHandler
{
    private class DbTable
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public IEnumerable<DbTableColumn> Properties { get; set; }
    }

    private class DbTableColumn
    {
        public string Name { get; set; }
        public bool IsPrimaryKey { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
    }
    private DbTable[] tables;

    private string GetDisplayName(MemberInfo memberInfo)
    {
        var ret = memberInfo.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName;
        if (!string.IsNullOrEmpty(ret))
            return ret;
        ret = memberInfo.GetCustomAttribute<CommentAttribute>()?.Comment;
        if (!string.IsNullOrEmpty(ret))
            return ret;
        return memberInfo.Name;
    }

    public FieldForGet GetDbViewInfo(FieldsForPostContainer request)
    {
        if (tables == null)
        {
            IEntityType[] entityTypes = null;
            using (var dbContext = CreateDbContext())
                entityTypes = dbContext.Model.GetEntityTypes().ToArray();

            if (entityTypes == null)
                throw new ApplicationException($"entityTypes为空！");
            tables = entityTypes.Select(t => new DbTable()
            {
                Name = t.GetTableName(),
                DisplayName = GetDisplayName(t.ClrType),
                Properties = t.GetProperties().Select(p => new DbTableColumn()
                {
                    Name = p.Name,
                    IsPrimaryKey = p.IsPrimaryKey(),
                    DisplayName = GetDisplayName(p.PropertyInfo),
                    Description = p.PropertyInfo.GetCustomAttribute<DescriptionAttribute>()?.Description
                })
            }).ToArray();
        }
        List<FieldForGet> list = new List<FieldForGet>();
        foreach (var table in tables)
        {
            var tableBodyRowList = new List<FieldForGet>();
            foreach (var item in table.Properties)
            {
                tableBodyRowList.Add(new FieldForGet()
                {
                    Type = FieldType.ContainerTableTr,
                    Children =
                    [
                        new FieldForGet(){ Type = FieldType.ContainerTableTd, Value=item.Name },
                            new FieldForGet(){ Type = FieldType.ContainerTableTd, Value=item.DisplayName },
                            new FieldForGet()
                            {
                                Type = FieldType.ContainerTableTd,
                                Children =
                                [
                                    new FieldForGet(){ Type = FieldType.HtmlPre, Value=item.Description },
                                ]
                            }
                    ]
                });
            }
            list.Add(new FieldForGet()
            {
                Id = table.Name,
                Type = FieldType.ContainerGroup,
                Name = $"{table.Name} - {table.DisplayName}",
                Children = [
                    new FieldForGet()
                        {
                            Type = FieldType.ContainerTable,
                            ContainerTable_Bordered = true,
                            Children = [
                                new()
                                {
                                    Type = FieldType.ContainerTableHead,
                                    Theme = FieldTheme.Light,
                                    Children = [
                                        new ()
                                        {
                                            Type = FieldType.ContainerTableTr,
                                            Children = [
                                                new FieldForGet(){ Type = FieldType.ContainerTableTh, Value="字段名" },
                                                new FieldForGet(){ Type = FieldType.ContainerTableTh, Value="显示名" },
                                                new FieldForGet(){ Type = FieldType.ContainerTableTh, Value="描述" },
                                            ]
                                        }
                                    ]
                                },
                                new()
                                {
                                    Type = FieldType.ContainerTableBody,
                                    Children = tableBodyRowList
                                }
                            ]
                        }
                ]
            });
        }
        return new FieldForGet() { Type = FieldType.ContainerTab, Children = list };
    }
}
