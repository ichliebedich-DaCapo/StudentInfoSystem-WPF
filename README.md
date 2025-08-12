# 学生信息管理系统 (Student Information System)

## 概述

这是一个`正在开发中的`现代化学生信息管理系统，目的是为了完成学校的程序设计作业，采用WPF框架开发，使用Material Design设计语言构建美观的用户界面。系统提供了完整的学生信息管理功能，包括增删改查、多维度统计以及个性化设置。



#### 这是临时的统计页面（学生信息页面还没做好就不展示了）
![界面1](./User/Resource/sample_1.png)

#### 这是设置页面（由于是在Visual Studio里截的图，所以边框会有一些字）
![界面2](./User/Resource/sample_2.png)

#### 这是深色主题下的界面
![界面3](./User/Resource/sample_3.png)

#### 这是启用了背景图片后的（目前还没实现指定加载背景图片，背景图片我也不知道哪扒来的）
![界面4](./User/Resource/sample_4.png)

#### 这是深色主题下的背景图片
![界面5](./User/Resource/sample_5.png)

## 主要功能

1. **学生信息管理**：
    - 完整的学生信息录入（学号、姓名、学院、班级等）
    - 按学号、姓名、学院等多种方式查询
    - 学生信息的编辑与删除
    - 分页展示学生数据

2. **统计分析**：
    - 学院/专业/班级分布统计
    - 性别比例分析
    - 宿舍使用情况统计
    - 生源地分布统计
    - 动态图表展示（饼图、柱状图、折线图）

3. **系统设置**：
    - 深色/浅色主题切换
    - 背景图片设置
    - 界面元素动画效果控制
    - 自动保存配置

4. **数据管理**：
    - 数据导入导出
    - 本地设置自动保存
    - 数据重置功能

## 技术栈

- **框架**：
    - .NET 8
    - WPF
    - MVVM架构模式

- **UI组件库**：
    - Material Design In XAML Toolkit
    - LiveChartsCore (图表库)

- **核心特性**：
    - 依赖注入
    - JSON序列化存储
    - 异步数据操作
    - 现代化UI动画
    - 响应式设计

## 项目结构

```
StudentInfoSystem/
├── Core/                      # 核心业务逻辑
│   ├── Models/                # 数据模型
│   ├── Enums/                 # 枚举类型
│   ├── Interfaces/            # 服务接口
│   ├── Utils/                 # 工具类
│   └── MockImplementations/   # 模拟服务实现
│
├── UI/                        # 用户界面层
│   ├── Resources/             # 资源文件
│   │   ├── Styles/           # 样式和模板
│   │   └── Converters/        # 值转换器
│   │
│   ├── Services/              # UI服务
│   ├── ViewModels/            # 视图模型
│   ├── Views/                 # 视图组件
│   │   ├── Component/         # 可复用控件
│   │   └── Pages/             # 功能页面
│   │
│   ├── Models/                # UI模型
│   ├── Utils/                 # UI工具类
│   ├── Bootstrapper.cs        # 依赖注入
│   └── App.xaml               # 应用入口
│
└── Tests/                     # 单元测试项目
```

## 特色功能亮点

1. **现代化UI设计**：
    - 毛玻璃效果卡片
    - 平滑动画过渡
    - 自适应布局
    - 主题色定制

2. **智能数据管理**：
   ```csharp
   // 自动保存机制示例
   private async void AutoSave()
   {
       _saveToken?.Cancel();
       _saveToken = new CancellationTokenSource();
       
       await Task.Delay(500, _saveToken.Token);
       await JsonSettings.SaveAsync(this);
   }
   ```

3. **交互式统计图表**：
   ```xml
   <lvc:CartesianChart Series="{Binding CollegeComparisonSeries}" 
                      XAxes="{Binding CollegeComparisonXAxis}">
   </lvc:CartesianChart>
   ```

4. **个性化设置**：
   ```csharp
   // 主题切换实现
   public static void ApplyTheme(bool isDarkTheme)
   {
       var themeUri = isDarkTheme
           ? new Uri("/Resources/Themes/DarkTheme.xaml", UriKind.Relative)
           : new Uri("/Resources/Themes/LightTheme.xaml", UriKind.Relative);
       app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = themeUri });
   }
   ```

## 运行与构建

### 环境要求
- .NET 8 SDK
- Visual Studio 2022 (推荐)

### 构建步骤
1. 克隆仓库：
   ```bash
   git clone https://gitcode.com/ichliebedich-DaCapo/StudentInfoSystem-WPF.git
   ```
2. 打开解决方案文件：
   ```
   StudentInfoSystem.sln
   ```
3. 设置启动项目：
    - 选择 `StudentInfoSystem.UI` 为启动项目
4. 构建并运行：
    - 按 F5 启动调试

### 测试运行
```bash
dotnet test StudentInfoSystem.Tests
```


## 未来计划
- 实现云同步功能
- 添加考勤管理模块
- 开发移动端应用
- 增加数据导入/导出模板定制

## 许可证
MIT License