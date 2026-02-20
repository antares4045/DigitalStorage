для сборки ставим дотнет (я использовал 10.0.103)

установка зависимостей:

```powershell
dotnet restore
```

дистклин:

```powershell
Remove-Item -Recurse -Force bin, obj, Assemblies -ErrorAction SilentlyContinue
```

сборка:

```powershell
dotnet build -c Release
```

как делать диалог подтверждения я не разобрался а в остальном какбудто ок
