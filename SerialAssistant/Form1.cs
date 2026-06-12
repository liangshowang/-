namespace SerialAssistant;

/// <summary>
/// 串口调试助手 - 主窗体
/// </summary>
public partial class Form1 : Form
{
    // ========== 布局容器 ==========
    private Panel _panelConfig = null!;
    private SplitContainer _splitMain = null!;
    private StatusStrip _statusBar = null!;

    // ========== 串口配置控件（第3步新增）==========
    private ComboBox _cmbPort = null!;          // 端口号
    private ComboBox _cmbBaudRate = null!;      // 波特率
    private ComboBox _cmbDataBits = null!;      // 数据位
    private ComboBox _cmbStopBits = null!;      // 停止位
    private ComboBox _cmbParity = null!;        // 校验位
    private ComboBox _cmbFlowControl = null!;   // 流控制

    private Button _btnOpen = null!;             // 打开/关闭串口
    private Button _btnRefresh = null!;          // 刷新端口列表

    // ========== 构造函数 ==========
    public Form1()
    {
        InitializeComponent();
        InitializeLayout();
        InitializeConfigPanel();    // 第3步：初始化配置区控件
        Load += Form1_Load;
    }

    /// <summary>
    /// 窗体加载完成后触发
    /// </summary>
    private void Form1_Load(object? sender, EventArgs e)
    {
        _splitMain.Panel1MinSize = 200;
        _splitMain.Panel2MinSize = 200;
        _splitMain.SplitterDistance = 500;
    }

    /// <summary>
    /// 第2步：搭建三大布局区域
    /// </summary>
    private void InitializeLayout()
    {
        _splitMain = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
        };

        _panelConfig = new Panel
        {
            Dock = DockStyle.Top,
            Height = 100,                       // 第3步从80调到100，给按钮行留空间
            BackColor = Color.FromArgb(245, 245, 245),
        };

        _statusBar = new StatusStrip { Dock = DockStyle.Bottom };
        var lblStatus = new ToolStripStatusLabel { Text = "就绪" };
        _statusBar.Items.Add(lblStatus);

        Controls.Add(_splitMain);
        Controls.Add(_panelConfig);
        Controls.Add(_statusBar);
    }

    // ═══════════════════════════════════════════════════════════
    //  第3步：串口配置区 —— ComboBox、Label、Button
    // ═══════════════════════════════════════════════════════════

    /// <summary>
    /// 创建6个配置下拉框 + 标签 + 按钮，放在顶部面板内
    /// </summary>
    private void InitializeConfigPanel()
    {
        // ── 定义列参数 ──
        int colWidth = 155;      // 每列宽度
        int colGap = 8;          // 列间距
        int startX = 10;         // 起始X
        int labelY = 6;          // 标签Y
        int comboY = 24;         // 下拉框Y
        int labelH = 16;         // 标签高度
        int comboH = 25;         // 下拉框高度

        // ── 辅助方法：创建 Label + ComboBox 对 ──
        ComboBox AddComboColumn(string labelText, int colIndex)
        {
            int x = startX + colIndex * (colWidth + colGap);

            var lbl = new Label
            {
                Text = labelText,
                Location = new Point(x, labelY),
                Size = new Size(colWidth, labelH),
                AutoSize = false,
            };

            var cmb = new ComboBox
            {
                Location = new Point(x, comboY),
                Size = new Size(colWidth, comboH),
                DropDownStyle = ComboBoxStyle.DropDownList,  // 不可编辑，只能选
            };

            _panelConfig.Controls.Add(lbl);
            _panelConfig.Controls.Add(cmb);
            return cmb;
        }

        // ── 6 列配置项 ──
        _cmbPort = AddComboColumn("端口号", 0);
        _cmbBaudRate = AddComboColumn("波特率", 1);
        _cmbDataBits = AddComboColumn("数据位", 2);
        _cmbStopBits = AddComboColumn("停止位", 3);
        _cmbParity = AddComboColumn("校验位", 4);
        _cmbFlowControl = AddComboColumn("流控制", 5);

        // ── 填充下拉选项 ──
        // 波特率：常见值
        _cmbBaudRate.Items.AddRange(["1200", "2400", "4800", "9600", "19200",
                                      "38400", "57600", "115200", "230400", "460800", "921600"]);
        _cmbBaudRate.SelectedIndex = 3;  // 默认9600

        // 数据位：5,6,7,8
        _cmbDataBits.Items.AddRange(["5", "6", "7", "8"]);
        _cmbDataBits.SelectedIndex = 3;  // 默认8

        // 停止位
        _cmbStopBits.Items.AddRange(["1", "1.5", "2"]);
        _cmbStopBits.SelectedIndex = 0;  // 默认1

        // 校验位
        _cmbParity.Items.AddRange(["None", "Odd", "Even", "Mark", "Space"]);
        _cmbParity.SelectedIndex = 0;    // 默认None

        // 流控制
        _cmbFlowControl.Items.AddRange(["None", "XOnXOff", "RequestToSend", "RequestToSendXOnXOff"]);
        _cmbFlowControl.SelectedIndex = 0;

        // ── 端口号：注册 DropDown 事件，下拉时动态刷新可用端口 ──
        _cmbPort.DropDown += CmbPort_DropDown;

        // ── 按钮 ──
        int btnY = comboY + comboH + 8;  // 按钮在 ComboBox 下方
        int btnW = 90;
        int btnH = 28;

        _btnOpen = new Button
        {
            Text = "打开串口",
            Location = new Point(startX, btnY),
            Size = new Size(btnW, btnH),
        };
        // Click 事件先不绑——第4步才写打开逻辑

        _btnRefresh = new Button
        {
            Text = "刷新",
            Location = new Point(startX + btnW + 8, btnY),
            Size = new Size(60, btnH),
        };
        _btnRefresh.Click += BtnRefresh_Click;  // 刷新按钮直接绑事件

        _panelConfig.Controls.Add(_btnOpen);
        _panelConfig.Controls.Add(_btnRefresh);
    }

    /// <summary>
    /// 点击端口下拉框时触发 —— 刷新系统可用串口列表
    /// </summary>
    private void CmbPort_DropDown(object? sender, EventArgs e)
    {
        _cmbPort.Items.Clear();
        string[] ports = System.IO.Ports.SerialPort.GetPortNames();

        if (ports.Length == 0)
        {
            _cmbPort.Items.Add("(无可用串口)");
        }
        else
        {
            _cmbPort.Items.AddRange(ports);
        }
    }

    /// <summary>
    /// 点击"刷新"按钮 —— 手动刷新端口列表
    /// </summary>
    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        // 和 DropDown 一样的逻辑，但用按钮触发
        _cmbPort.Items.Clear();
        string[] ports = System.IO.Ports.SerialPort.GetPortNames();

        if (ports.Length == 0)
        {
            _cmbPort.Items.Add("(无可用串口)");
        }
        else
        {
            _cmbPort.Items.AddRange(ports);
        }

        if (ports.Length > 0)
            _cmbPort.SelectedIndex = 0;
    }
}
