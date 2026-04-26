using JuliaFractalExplorer.Colors;
using JuliaFractalExplorer.Core;
using JuliaFractalExplorer.Fractal;
using JuliaFractalExplorer.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JuliaFractalExplorer
{
    public partial class MainForm : Form
    {
        private readonly ColorService _colors = AppServiceLocator.ColorService;
        private readonly ZoomManager _zoom = AppServiceLocator.ZoomManager;
        private readonly FractalRenderer _renderer = AppServiceLocator.Renderer;
        private readonly JuliaParameters _params = AppServiceLocator.Parameters;

        private CancellationTokenSource _cts = new CancellationTokenSource();
        private FractalPictureBox _fractalBox;

        public MainForm()
        {
            InitializeComponent();
            cmbType.SelectedIndex = 0;
            SetupFractalBox();
            SetupColorPresets();
            SetupEventHandlers();
            RenderAsync(); 
        }

        private void SetupFractalBox()
        {
            _fractalBox = new FractalPictureBox();
            _fractalBox.ZoomRequested += OnZoomIn;
            _fractalBox.ZoomOutRequested += OnZoomOut;
            panelMain.Controls.Add(_fractalBox);
        }

        private void SetupColorPresets()
        {
            foreach (var provider in _colors.All)
            {
                var btn = new ColorPresetButton(provider);
                btn.PresetSelected += OnPresetSelected;
                btn.Selected = provider.Name == _colors.Current.Name;
                flpPresets.Controls.Add(btn);
            }
        }

        private void SetupEventHandlers()
        {
            trkIterations.Scroll += (s, e) =>
            {
                _params.MaxIterations = trkIterations.Value;
                lblIterations.Text = "Iteratii: " + trkIterations.Value;
                RenderAsync();
            };

            nudCR.ValueChanged += (s, e) => { _params.CR = (double)nudCR.Value; RenderAsync(); };
            nudCI.ValueChanged += (s, e) => { _params.CI = (double)nudCI.Value; RenderAsync(); };

            cmbType.SelectedIndexChanged += (s, e) =>
            {
                _params.Type = (FractalType)cmbType.SelectedIndex;
                pnlGrid.Visible = _params.Type == FractalType.MultipleJulia;
                if (pnlGrid.Visible) _zoom.Reset();
                RenderAsync();
            };

            nudGridRows.ValueChanged += (s, e) => { _params.GridRows = (int)nudGridRows.Value; RenderAsync(); };
            nudGridCols.ValueChanged += (s, e) => { _params.GridCols = (int)nudGridCols.Value; RenderAsync(); };
        }

        private void OnZoomIn(object sender, PointF pt)
        {
            if (_params.Type == FractalType.MultipleJulia) return;
            _zoom.ZoomIn(pt.X, pt.Y, _fractalBox.Width, _fractalBox.Height);
            lblZoom.Text = string.Format("Zoom: {0:F0}x", Math.Pow(1.0 / 0.35, _zoom.Depth));
            RenderAsync();
        }

        private void OnPresetSelected(object sender, IColorProvider provider)
        {
            _colors.Select(provider.Name);
            foreach (Control ctrl in flpPresets.Controls)
            {
                var btn = ctrl as ColorPresetButton;
                if (btn != null) btn.Selected = btn == sender;
            }
            RenderAsync();
        }

        private void OnZoomOut(object sender, EventArgs e)
        {
            _zoom.ZoomOut();
            lblZoom.Text = _zoom.Depth == 0 ? "Zoom: 1x"
                : string.Format("Zoom: {0:F0}x", Math.Pow(1.0 / 0.35, _zoom.Depth));
            RenderAsync();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            _zoom.Reset();
            lblZoom.Text = "Zoom: 1x";
            RenderAsync();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                Filter = "PNG Image|*.png",
                FileName = "julia_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
                _fractalBox.Image?.Save(dlg.FileName,
                    System.Drawing.Imaging.ImageFormat.Png);
            dlg.Dispose();
        }

        private async void RenderAsync()
        {
            _cts.Cancel();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            _fractalBox.IsRendering = true;
            _fractalBox.ShowLoading();

            try
            {
                var vp = _zoom.Current;
                var p = _params.Clone();
                var colors = _colors.Current;
                int w = Math.Max(_fractalBox.Width, 100);
                int h = Math.Max(_fractalBox.Height, 100);

                var bmp = await Task.Run(() =>
                {
                    if (p.Type == FractalType.SingleJulia)
                        return _renderer.RenderSingle(vp, p, colors, w, h);
                    else
                        return _renderer.RenderGrid(p, colors, w, h);
                });

                if (!token.IsCancellationRequested)
                {
                    if (_fractalBox.Image != null) _fractalBox.Image.Dispose();
                    _fractalBox.Image = bmp;
                }
            }
            catch (OperationCanceledException) { }
            finally
            {
                _fractalBox.IsRendering = false;
            }
        }
    }
}
