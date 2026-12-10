using System;
using Microsoft.EntityFrameworkCore;
using Quick.Fields;
using Quick.Utils;

namespace Quick.EntityFrameworkCore.Plus;

public partial class AbstractDbContextConfigHandler
{
    public const string Quick_EntityFrameworkCore_Plus_AbstractDbContextConfigHandler_IsReadOnly = nameof(Quick_EntityFrameworkCore_Plus_AbstractDbContextConfigHandler_IsReadOnly);
    private const string BTN_TEST = nameof(BTN_TEST);
    private const string BTN_INIT = nameof(BTN_INIT);
    private const string BTN_BACKUP_D3B = nameof(BTN_BACKUP_D3B);
    private const string BTN_BACKUP_XLSX = nameof(BTN_BACKUP_XLSX);
    private const string BTN_UPLOAD = nameof(BTN_UPLOAD);
    private const string BTN_DOWNLOAD = nameof(BTN_DOWNLOAD);
    private const string BTN_RESTORE = nameof(BTN_RESTORE);
    private const string BTN_DELETE = nameof(BTN_DELETE);

    private const string EXECUTE_INIT = nameof(EXECUTE_INIT);
    private const string EXECUTE_RESTORE = nameof(EXECUTE_RESTORE);
    private const string EXECUTE_DELETE = nameof(EXECUTE_DELETE);

    /// <summary>
    /// 备份目录
    /// </summary>
    public static string BackupDir { get; set; } = "Backup";
    /// <summary>
    /// 备份文件前缀
    /// </summary>
    public static string BackupFilePrefix { get; set; } = "数据库备份";
    /// <summary>
    /// 是否启用操作按钮
    /// </summary>
    public static bool EnableOperateButtons { get; set; } = true;
    /// <summary>
    /// 是否启用测试按钮
    /// </summary>
    public static bool EnableTestButton { get; set; } = true;
    /// <summary>
    /// 是否启用初始化按钮
    /// </summary>
    public static bool EnableInitButton { get; set; } = true;
    /// <summary>
    /// 是否启用还原按钮
    /// </summary>
    public static bool EnableRestoreButtons { get; set; } = true;
    /// <summary>
    /// 是否启用备份按钮
    /// </summary>
    public static bool EnableBackupButtons { get; set; } = true;

    /// <summary>
    /// 创建操作用数据库上下文
    /// </summary>
    public static Func<IDbContextConfigHandler, DbContext> CreateDbContextForOperateFunc { get; set; } = null;


    public virtual void Test()
    {
        using (var dbContext = new TestDbContext(GetTestDbContextConfigHandler()))
            dbContext.Test();
    }

    public virtual void Validate() { }

    protected FieldForGet getCommonGroup(FieldsForPostContainer request, bool isReadOnly, params FieldForGet[] otherFields)
    {
        var list = new List<FieldForGet>();
        if (request != null)
        {
            //测试
            if (request.IsFieldIdsMatch(BTN_TEST))
            {
                try
                {
                    Test();
                    list.Add(new FieldForGet()
                    {
                        Name = "成功",
                        Description = $"测试连接成功！",
                        Type = FieldType.MessageBox
                    });
                }
                catch (Exception ex)
                {
                    list.Add(new FieldForGet()
                    {
                        Name = "错误",
                        Description = $"测试连接时出错，原因：{ExceptionUtils.GetExceptionString(ex)}",
                        Type = FieldType.MessageBox
                    });
                }
            }
            //按钮_初始化
            else if (request.IsFieldIdsMatch(BTN_INIT))
            {
                list.Add(new()
                {
                    Type = FieldType.ContainerRow,
                    Children = [
                        new(){
                            Id = EXECUTE_INIT,
                            Name = "初始化",
                            Description = $"初始化数据库会删除之前的表，再创建新的表结构，最后填充初始化数据，确认要继续?",
                            Type = FieldType.MessageBox,
                            PostOnChanged = true,
                            MessageBox_CanCancel =true
                        }]
                });
            }
            //执行_初始化
            else if (request.IsFieldIdsMatch(EXECUTE_INIT))
            {
                var messageBoxResult = request.GetFieldValue(request.FieldIds);
                if (messageBoxResult == FieldForGet.MESSAGEBOX_VALUE_OK)
                {
                    try
                    {
                        DatabaseEnsureDeleted(CreateDbContext);
                        DatabaseEnsureCreatedAndUpdated(CreateDbContext);
                        DatabaseFillInitData(CreateDbContext);

                        list.Add(new FieldForGet()
                        {
                            Name = "成功",
                            Description = "初始化成功！",
                            Type = FieldType.MessageBox,
                            MessageBox_CanCancel = false,
                            PostOnChanged = true
                        });
                    }
                    catch (Exception ex)
                    {
                        list.Add(new FieldForGet()
                        {
                            Name = "错误",
                            Description = $"初始化时出错，原因：{ExceptionUtils.GetExceptionString(ex)}",
                            Type = FieldType.MessageBox,
                            MessageBox_CanCancel = false,
                            PostOnChanged = true
                        });
                    }
                }
            }
            //备份为d3b文件
            else if (request.IsFieldIdsMatch(BTN_BACKUP_D3B))
            {
                try
                {
                    var backupFile = $"{BackupFilePrefix}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.d3b";
                    var dbContextBackupContext = new DbContextBackup.D3b.D3bDbContextBackupContext(GetModelsJsonSerializerContextFunc);
                    dbContextBackupContext.Backup(CreateDbContext(), Path.Combine(BackupDir, backupFile));
                    list.Add(new FieldForGet()
                    {
                        Name = "成功",
                        Description = $"备份完成，文件：{backupFile}",
                        Type = FieldType.MessageBox,
                        MessageBox_CanCancel = false,
                        PostOnChanged = true
                    });
                }
                catch (Exception ex)
                {
                    list.Add(new FieldForGet()
                    {
                        Name = "错误",
                        Description = $"备份时出错，原因：{ExceptionUtils.GetExceptionString(ex)}",
                        Type = FieldType.MessageBox,
                        MessageBox_CanCancel = false,
                        PostOnChanged = true
                    });
                }
            }
            //备份为xlsx文件
            else if (request.IsFieldIdsMatch(BTN_BACKUP_XLSX))
            {
                try
                {
                    var backupFile = $"{BackupFilePrefix}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
                    var dbContextBackupContext = new DbContextBackup.Excel.XlsxDbContextBackupContext(GetModelsJsonSerializerContextFunc);
                    dbContextBackupContext.Backup(CreateDbContext(), Path.Combine(BackupDir, backupFile));
                    list.Add(new FieldForGet()
                    {
                        Name = "成功",
                        Description = $"备份完成，文件：{backupFile}",
                        Type = FieldType.MessageBox,
                        MessageBox_CanCancel = false,
                        PostOnChanged = true
                    });
                }
                catch (Exception ex)
                {
                    list.Add(new FieldForGet()
                    {
                        Name = "错误",
                        Description = $"备份时出错，原因：{ExceptionUtils.GetExceptionString(ex)}",
                        Type = FieldType.MessageBox,
                        MessageBox_CanCancel = false,
                        PostOnChanged = true
                    });
                }
            }
        }


        if (otherFields != null)
            list.AddRange(otherFields);

        if (EnableOperateButtons)
        {
            if (EnableTestButton)
            {
                list.Add(new FieldForGet()
                {
                    Id = BTN_TEST,
                    Name = "测试",
                    Type = FieldType.Button,
                    MarginRight = 1,
                    MarginBottom = 1
                });
            }
            if (!isReadOnly && EnableInitButton)
            {
                list.Add(new FieldForGet()
                {
                    Id = BTN_INIT,
                    Name = "初始化",
                    Type = FieldType.Button,
                    MarginRight = 1,
                    MarginBottom = 1
                });
            }
            if (EnableBackupButtons)
            {
                list.Add(new FieldForGet()
                {
                    Id = BTN_BACKUP_D3B,
                    Name = "备份[d3b]",
                    Type = FieldType.Button,
                    MarginRight = 1,
                    MarginBottom = 1
                });
                list.Add(new FieldForGet()
                {
                    Id = BTN_BACKUP_XLSX,
                    Name = "备份[xlsx]",
                    Type = FieldType.Button,
                    MarginRight = 1,
                    MarginBottom = 1
                });
            }
        }
        return new()
        {
            Type = FieldType.ContainerGroup,
            Name = "常规",
            Children = list
        };
    }

    protected FieldForGet getAdvanceGroup(bool isReadOnly, params FieldForGet[] otherFields)
    {
        var list = new List<FieldForGet>();
        if (otherFields != null)
            list.AddRange(otherFields);
        list.Add(new()
        {
            Id = nameof(ConnectTimeout),
            Name = "连接超时",
            Description = "单位：秒",
            Input_AllowBlank = false,
            Type = FieldType.InputNumber,
            Input_ReadOnly = isReadOnly,
            Value = ConnectTimeout.ToString()
        });
        list.Add(new()
        {
            Id = nameof(CommandTimeout),
            Name = "命令超时",
            Description = "单位：秒",
            Input_AllowBlank = false,
            Type = FieldType.InputNumber,
            Input_ReadOnly = isReadOnly,
            Value = CommandTimeout.ToString()
        });
        return new()
        {
            Type = FieldType.ContainerGroup,
            Name = "高级",
            Children = list
        };
    }


    protected FieldForGet getRestoreGroup(FieldsForPostContainer request, bool isReadOnly, params FieldForGet[] otherFields)
    {
        var backupDi = new DirectoryInfo(BackupDir);
        if (!backupDi.Exists)
            backupDi.Create();

        var list = new List<FieldForGet>();
        if (request != null)
        {
            //按钮_上传
            if (request.IsFieldIdsMatch(BTN_UPLOAD))
            {
                var field = request.GetField(BTN_UPLOAD);
                var files = field.Value.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
                foreach (var file in files)
                {
                    var fs = new FileInfo(file);
                    fs.MoveTo(Path.Combine(BackupDir, fs.Name));
                }
                field.Value = null;
            }
            //按钮_还原
            else if (request.IsFieldIdsMatch("*", BTN_RESTORE))
            {
                var file = request.FieldIds[0];
                list.Add(new()
                {
                    Id = file,
                    Type = FieldType.ContainerRow,
                    Children = [
                        new(){
                            Id = EXECUTE_RESTORE,
                            Name = "还原",
                            Description = $"确定要使用备份文件[{Path.GetFileName(file)}]进行还原?",
                            Type = FieldType.MessageBox,
                            PostOnChanged = true,
                            MessageBox_CanCancel =true
                        }]
                });
            }
            //执行_还原
            else if (request.IsFieldIdsMatch("*", EXECUTE_RESTORE))
            {
                var messageBoxResult = request.GetFieldValue(request.FieldIds);
                if (messageBoxResult == FieldForGet.MESSAGEBOX_VALUE_OK)
                {
                    var backupFile = request.FieldIds[0];
                    try
                    {
                        //先删除表结构，再创建
                        DatabaseEnsureDeleted(CreateDbContext);
                        DatabaseEnsureCreatedAndUpdated(CreateDbContext);
                        DbContextBackup.DbContextBackupContext dbContextBackupContext = null;
                        //开始还原
                        var backupFileExtension = Path.GetExtension(backupFile).ToLower();
                        switch (backupFileExtension)
                        {
                            case ".d3b":
                                dbContextBackupContext = new DbContextBackup.D3b.D3bDbContextBackupContext(GetModelsJsonSerializerContextFunc);
                                break;
                            case ".xlsx":
                                dbContextBackupContext = new DbContextBackup.Excel.XlsxDbContextBackupContext(GetModelsJsonSerializerContextFunc);
                                break;
                            default:
                                throw new FormatException($"未知备份文件格式[{backupFileExtension}]");
                        }
                        dbContextBackupContext.Restore(CreateDbContext(), backupFile);
                        list.Add(new FieldForGet()
                        {
                            Name = "成功",
                            Description = $"还原完成",
                            Type = FieldType.MessageBox
                        });
                    }
                    catch (Exception ex)
                    {
                        list.Add(new FieldForGet()
                        {
                            Name = "错误",
                            Description = $"还原时出错，原因：{ExceptionUtils.GetExceptionString(ex)}",
                            Type = FieldType.MessageBox
                        });
                    }
                }
            }
            //按钮_删除
            else if (request.IsFieldIdsMatch("*", BTN_DELETE))
            {
                var file = request.FieldIds[0];
                list.Add(new()
                {
                    Id = file,
                    Type = FieldType.ContainerRow,
                    Children = [
                        new(){
                            Id = EXECUTE_DELETE,
                            Name = "删除",
                            Description = $"确定要删除备份文件[{Path.GetFileName(file)}]?",
                            Type = FieldType.MessageBox,
                            PostOnChanged = true,
                            MessageBox_CanCancel =true
                        }]
                });
            }
            //执行_删除
            else if (request.IsFieldIdsMatch("*", EXECUTE_DELETE))
            {
                var messageBoxResult = request.GetFieldValue(request.FieldIds);
                if (messageBoxResult == FieldForGet.MESSAGEBOX_VALUE_OK)
                {
                    var backupFile = request.FieldIds[0];
                    try
                    {
                        File.Delete(backupFile);
                    }
                    catch (Exception ex)
                    {
                        list.Add(new FieldForGet()
                        {
                            Name = "错误",
                            Description = $"删除时出错，原因：{ExceptionUtils.GetExceptionString(ex)}",
                            Type = FieldType.MessageBox
                        });
                    }
                }
            }
        }
        if (otherFields != null)
            list.AddRange(otherFields);

        var rowList = new List<FieldForGet>();
        foreach (var backupFile in backupDi.GetFiles("*.d3b").Concat(backupDi.GetFiles("*.xlsx")))
        {
            var operateButtonList = new List<FieldForGet>
                {
                    new() { Id = BTN_DOWNLOAD, Type = FieldType.Download,Value = backupFile.FullName, Name = "下载" }
                };
            if (!isReadOnly)
            {
                operateButtonList.Add(new() { Id = BTN_RESTORE, Type = FieldType.Button, Name = "还原" });
            }
            operateButtonList.Add(new() { Id = BTN_DELETE, Type = FieldType.Button, Name = "删除", Theme = FieldTheme.Danger });

            rowList.Add(new()
            {
                Id = backupFile.FullName,
                Type = FieldType.ContainerTableTr,
                Children =
                [
                    new (){Type = FieldType.ContainerTableTd,Value = backupFile.Name},
                        new (){Type = FieldType.ContainerTableTd,Value = storageUSC.GetString(backupFile.Length,1,true)+"B"},
                        new ()
                        {
                            Type = FieldType.ContainerTableTd,
                            Children =
                            [
                                new ()
                                {
                                    Type = FieldType.ButtonGroup,
                                    Children=operateButtonList
                                }
                            ]
                        }
                ]
            });
        }
        list.Add(new()
        {
            Type = FieldType.ButtonGroup,
            Children =
            [
                new()
                    {
                        Id = BTN_UPLOAD,
                        Type = FieldType.Upload,
                        MarginBottom = 2,
                        Name = "上传",
                        Upload_FileFilter=".d3b,.xlsx"
                    }
            ]
        });
        list.Add(new()
        {
            Type = FieldType.ContainerTable,
            ContainerTable_Hoverable = true,
            ContainerTable_Bordered = true,
            Children =
            [
                new ()
                    {
                        Type = FieldType.ContainerTableHead,
                        Theme = FieldTheme.Light,
                        Children =
                        [
                            new ()
                            {
                                Type = FieldType.ContainerTableTr,
                                Children =
                                [
                                    new (){ Type = FieldType.ContainerTableTh,Value="备份文件"},
                                    new (){ Type = FieldType.ContainerTableTh,Value="文件大小"},
                                    new (){ Type = FieldType.ContainerTableTh,Value="操作"}
                                ]
                            }
                        ]
                    },
                    new ()
                    {
                        Type = FieldType.ContainerTableBody,
                        Children = rowList
                    }
            ]
        });

        return new()
        {
            Type = FieldType.ContainerGroup,
            Name = "还原",
            Children = list
        };
    }
}
