
using ContoPro_kliensterv_strukturaltan.Models;
using ContoPro_kliensterv_strukturaltan.Services;
using System.Windows.Forms;

namespace ContoPro_kliensterv_strukturaltan
{
    public partial class Form1 : Form
    {
        private readonly DataGridView _accountantsGrid = new();
        private readonly DataGridView _customersGrid = new();
        private readonly DataGridView _assignmentsGrid = new();

        private readonly Button _syncButton = new();
        private readonly Button _addAccountantButton = new();
        private readonly Button _assignButton = new();
        private readonly Button _recalculateButton = new();
        private readonly Button _autoAssignButton = new();
        private readonly Button _removeAccountantButton = new();

        private readonly Label _summaryLabel = new();
        private readonly ComboBox _accountantSelector = new();
        private readonly ComboBox _customerSelector = new();

        private readonly BindingSource _accountantsSource = new();
        private readonly BindingSource _customersSource = new();
        private readonly BindingSource _assignmentsSource = new();

        private readonly List<Accountant> _accountants = new();
        private readonly List<CustomerWorkload> _customers = new();
        private readonly List<AssignmentRow> _assignments = new();

        private readonly WorkloadCalculator _calculator = new();
        private readonly ApiClient _apiClient = new();

        public Form1()
        {
            InitializeComponent();
            Controls.Clear();

            Text = "ContoPro - Kliensalkalmazás";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1200, 760);
            Width = 1280;
            Height = 820;

            InitializeLayout();
            SeedDefaultAccountants();
            BindData();
            RefreshSummary();
        }

        private void InitializeLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12)
            };

            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Controls.Add(root);

            var headerPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 0, 0, 8)
            };

            _syncButton.Text = "API szinkron";
            _syncButton.AutoSize = true;
            _syncButton.Click += async (_, _) => await SyncFromApiAsync();

            _addAccountantButton.Text = "Könyvelõ hozzáadása";
            _addAccountantButton.AutoSize = true;
            _addAccountantButton.Click += (_, _) => AddAccountant();

            _recalculateButton.Text = "Kapacitás újraszámítása";
            _recalculateButton.AutoSize = true;
            _recalculateButton.Click += (_, _) => RecalculateAssignments();

            _autoAssignButton.Text = "Automatikus hozzárendelés";
            _autoAssignButton.AutoSize = true;
            _autoAssignButton.Click += (_, _) => AutoAssignCustomers();

            _removeAccountantButton.Text = "Könyvelõ törlése";
            _removeAccountantButton.AutoSize = true;
            _removeAccountantButton.Click += (_, _) => RemoveSelectedAccountant();

            _summaryLabel.AutoSize = true;
            _summaryLabel.Padding = new Padding(12, 8, 0, 0);

            headerPanel.Controls.Add(_syncButton);
            headerPanel.Controls.Add(_addAccountantButton);
            headerPanel.Controls.Add(_recalculateButton);
            headerPanel.Controls.Add(_autoAssignButton);
            headerPanel.Controls.Add(_removeAccountantButton);
            headerPanel.Controls.Add(_summaryLabel);

            root.Controls.Add(headerPanel, 0, 0);

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };

            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            content.Controls.Add(CreateGroup("Könyvelõk", ConfigureAccountantsGrid()), 0, 0);
            content.Controls.Add(CreateGroup("Ügyfelek és becsült terhelés", ConfigureCustomersGrid()), 1, 0);
            content.Controls.Add(CreateGroup("Hozzárendelés", CreateAssignmentPanel()), 0, 1);
            content.Controls.Add(CreateGroup("Aktív hozzárendelések", ConfigureAssignmentsGrid()), 1, 1);

            root.Controls.Add(content, 0, 1);

            var footer = new Label
            {
                //Text = "API integrációra elõkészített WinForms kliens. A termékek és rendelések késõbb Hotcakes API-ból érkeznek.",
                Dock = DockStyle.Fill,
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0)
            };

            root.Controls.Add(footer, 0, 2);
        }

        private Control ConfigureAccountantsGrid()
        {
            ConfigureGrid(_accountantsGrid);
            _accountantsGrid.AutoGenerateColumns = false;

            _accountantsGrid.Columns.Add(TextColumn("Name", "Név"));
            _accountantsGrid.Columns.Add(TextColumn("Email", "E-mail"));
            _accountantsGrid.Columns.Add(TextColumn("MonthlyCapacityHours", "Havi kapacitás"));
            _accountantsGrid.Columns.Add(TextColumn("AssignedHours", "Kiosztott órák"));
            _accountantsGrid.Columns.Add(TextColumn("RemainingHours", "Szabad órák"));

            return _accountantsGrid;
        }

        private Control ConfigureCustomersGrid()
        {
            ConfigureGrid(_customersGrid);
            _customersGrid.AutoGenerateColumns = false;

            _customersGrid.Columns.Add(TextColumn("CompanyName", "Ügyfél"));
            _customersGrid.Columns.Add(TextColumn("ServiceName", "Szolgáltatás"));
            _customersGrid.Columns.Add(TextColumn("EstimatedHours", "Becsült óra"));
            _customersGrid.Columns.Add(TextColumn("AssignedAccountantName", "Könyvelõ"));

            return _customersGrid;
        }

        private Control ConfigureAssignmentsGrid()
        {
            ConfigureGrid(_assignmentsGrid);
            _assignmentsGrid.AutoGenerateColumns = false;

            _assignmentsGrid.Columns.Add(TextColumn("AccountantName", "Könyvelõ"));
            _assignmentsGrid.Columns.Add(TextColumn("CustomerName", "Ügyfél"));
            _assignmentsGrid.Columns.Add(TextColumn("EstimatedHours", "Óra / hó"));
            _assignmentsGrid.Columns.Add(TextColumn("AssignedAt", "Hozzárendelve"));

            return _assignmentsGrid;
        }

        private Control CreateAssignmentPanel()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(8)
            };

            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            panel.Controls.Add(new Label { Text = "Könyvelõ:", AutoSize = true }, 0, 0);
            panel.Controls.Add(_accountantSelector, 1, 0);
            _accountantSelector.Dock = DockStyle.Fill;
            _accountantSelector.Margin = new Padding(4);

            panel.Controls.Add(new Label { Text = "Ügyfél:", AutoSize = true }, 0, 1);
            panel.Controls.Add(_customerSelector, 1, 1);
            _customerSelector.Dock = DockStyle.Fill;
            _customerSelector.Margin = new Padding(4);

            _accountantSelector.DropDownStyle = ComboBoxStyle.DropDownList;
            _customerSelector.DropDownStyle = ComboBoxStyle.DropDownList;

            _assignButton.Text = "Hozzárendelés mentése";
            _assignButton.AutoSize = true;
            _assignButton.Click += (_, _) => SaveAssignment();

            panel.Controls.Add(_assignButton, 1, 2);

            return panel;
        }

        private async Task SyncFromApiAsync()
        {
            using (BeginAPI beginAPI = new BeginAPI())
            {
                // Megjelenítjük modális ablakként. 
                // A kód itt megáll, amíg a felhasználó meg nem nyomja az OK gombot.
                beginAPI.ShowDialog();
                // Showdialog lehet user szempontból jobb lenne, de ígyis sokáig tart az API hívás
                //ne pazaroljuk szegény felhasználó idejét a szükségesnél tovább
            }

            const string serviceProductTypeId = "4679e907-9844-424e-9959-b9709a185bc7";
            const string apiKey = "1-60e5eadc-ae58-49e7-a507-a10299599f5a";
            const string baseUrl = "http://20.123.44.72/DesktopModules/Hotcakes/API/rest/v1";

            var productsResponse = await _apiClient.GetAsync<HotcakesProductsResponseDto>(
                $"{baseUrl}/products?key={apiKey}");

            if (productsResponse?.Content?.Products == null)
            {
                MessageBox.Show("Nem sikerült lekérni a termékeket.");
                return;
            }

            var serviceProducts = productsResponse.Content.Products
                .Where(p => p.ProductTypeId == serviceProductTypeId)
                .ToDictionary(p => p.Bvin, p => p);

            var ordersResponse = await _apiClient.GetAsync<HotcakesOrdersResponseDto>(
                $"{baseUrl}/orders?key={apiKey}");

            if (ordersResponse?.Content == null || !ordersResponse.Content.Any())
            {
                MessageBox.Show("Nem sikerült lekérni a rendeléseket.");
                return;
            }

            _customers.Clear();

            foreach (var order in ordersResponse.Content)
            {
                var orderDetails = await _apiClient.GetAsync<HotcakesOrderDetailsResponseDto>(
                    $"{baseUrl}/orders/{order.Bvin}?key={apiKey}");

                if (orderDetails?.Content == null)
                    continue;

                var customerName = GetCustomerName(orderDetails.Content);

                foreach (var item in orderDetails.Content.Items)
                {
                    if (!serviceProducts.TryGetValue(item.ProductId, out var product))
                        continue;

                    //if (product.ProductName == "Teljeskörû könyvelés")
                    //    int estimatedHours = orderDetails.Content.GrandTotal / 2000;
                    //else
                    var estimatedHours = EstimateHoursFromProductName(product.ProductName) * item.Quantity;

                   
                    

                    _customers.Add(new CustomerWorkload
                    {
                        Id = Math.Abs($"{orderDetails.Content.Bvin}-{item.ProductId}".GetHashCode()),
                        CompanyName = customerName,
                        ServiceName = item.ProductName,
                        EstimatedHours = estimatedHours,
                        AssignedAccountantName = string.Empty
                    });
                }

                // miután feltöltötted a _customers listát az API-ból

                Console.WriteLine($"Customers BEFORE group: {_customers.Count}");


                /*
                var groupedCustomers = _customers
                    .GroupBy(c => new { c.CompanyName, c.ServiceName })
                    .Select(g => new CustomerWorkload
                    {
                        Id = Math.Abs($"{g.Key.CompanyName}-{g.Key.ServiceName}".GetHashCode()),
                        CompanyName = g.Key.CompanyName,
                        ServiceName = g.Key.ServiceName,
                        EstimatedHours = g.Sum(x => x.EstimatedHours),
                        AssignedAccountantName = string.Empty
                    })
                    .ToList();

                Console.WriteLine($"Customers AFTER group: {groupedCustomers.Count}");

                _customers.Clear();
                _customers.AddRange(groupedCustomers);
                */
               

                //INNEN EMELTEM KI
            }

            //KIEMELÉS KEZDETE
            //kiemeltem ezt a lista létrehozást a foreach-en kívülre
            //így nem fut le minden iterációnal
            var groupedCustomers = _customers
                   .Where(c => !string.IsNullOrWhiteSpace(c.CompanyName))
                   .GroupBy(c => new { c.CompanyName, c.ServiceName })
                   .Select(g => new CustomerWorkload
                   {
                       Id = Math.Abs($"{g.Key.CompanyName}-{g.Key.ServiceName}".GetHashCode()),
                       CompanyName = g.Key.CompanyName,
                       ServiceName = g.Key.ServiceName,
                       EstimatedHours = g.Sum(x => x.EstimatedHours),
                       AssignedAccountantName = string.Empty
                   })
                   .ToList();



            _customers.Clear();
            _customers.AddRange(groupedCustomers);

            _customersGrid.DataSource = groupedCustomers;
            //KIEMELÉS VÉGE




            BindData();
            RefreshSummary();

            MessageBox.Show(
                $"API szinkron sikeres. Betöltött ügyfélterhelések száma: {_customers.Count}",
                "Sikeres szinkron",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }



        private static string GetCustomerName(HotcakesOrderDetailsDto order)
        {
            if (!string.IsNullOrWhiteSpace(order.BillingAddress?.Company))
                return order.BillingAddress.Company;

            var fullName = $"{order.BillingAddress?.FirstName} {order.BillingAddress?.LastName}".Trim();

            if (!string.IsNullOrWhiteSpace(fullName))
                return fullName;


            return order.UserEmail;
        }

        private static int EstimateHoursFromProductName(string productName)
        {
            var lower = productName.ToLower();

            if (lower.Contains("30 perc"))
                return 1;

            if (lower.Contains("60 perc"))
                return 2;

            if (lower.Contains("90 perc"))
                return 3;

            if (lower.Contains("prémium"))
                return 6;

            if (lower.Contains("workshop"))
                return 4;

            if (lower.Contains("teljeskörû")) // bálint
                return 20;

            return 2;
        }

        private void SeedDefaultAccountants()
        {
            if (_accountants.Any())
                return;

            _accountants.AddRange(new[]
            {
        new Accountant
        {
            Id = 1,
            Name = "Kiss Anna",
            Email = "annakiss@contopro.hu",
            MonthlyCapacityHours = 160
        },
        new Accountant
        {
            Id = 2,
            Name = "Nagy Bence",
            Email = "bencenagy@contopro.hu",
            MonthlyCapacityHours = 160
        },
        new Accountant
        {
            Id = 3,
            Name = "Mulenga Mwansa",
            Email = "mulengamwansa@contopro.hu",
            MonthlyCapacityHours = 140
        },
        new Accountant
        {
            Id = 4,
            Name = "Varga Márk",
            Email = "markvarga@contopro.hu",
            MonthlyCapacityHours = 120
        }
    });
        }
        private void AddAccountant()
        {
            var name = PromptInput("Új könyvelõ hozzáadása", "Add meg a könyvelõ nevét:");

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "A név megadása kötelezõ.",
                    "Hiányzó adat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var hoursText = PromptInput("Új könyvelõ hozzáadása", "Add meg a havi kapacitást órában:");

            if (string.IsNullOrWhiteSpace(hoursText))
            {
                MessageBox.Show(
                    "A havi óraszám megadása kötelezõ.",
                    "Hiányzó adat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(hoursText, out var monthlyHours) || monthlyHours <= 0)
            {
                MessageBox.Show(
                    "A havi óraszám csak pozitív egész szám lehet.",
                    "Hibás adat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var newId = _accountants.Count == 0 ? 1 : _accountants.Max(x => x.Id) + 1;

            _accountants.Add(new Accountant
            {
                Id = newId,
                Name = name.Trim(),
                Email = $"{NormalizeEmailName(name)}@contopro.hu",
                MonthlyCapacityHours = monthlyHours
            });

            BindData();
            RecalculateAssignments();
        }

        private static string PromptInput(string title, string label)
        {
            using var form = new Form
            {
                Text = title,
                Width = 460,
                Height = 200,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var labelControl = new Label
            {
                Text = label,
                Left = 12,
                Top = 15,
                Width = 370
            };

            var textBox = new TextBox
            {
                Left = 12,
                Top = 42,
                Width = 370
            };

            var okButton = new Button
            {
                Text = "OK",
                Left = 250,
                Top = 105,
                Width = 85,
                Height = 32,
                DialogResult = DialogResult.OK
            };

            var cancelButton = new Button
            {
                Text = "Mégse",
                Left = 345,
                Top = 105,
                Width = 85,
                Height = 32,
                DialogResult = DialogResult.Cancel
            };

            form.Controls.Add(labelControl);
            form.Controls.Add(textBox);
            form.Controls.Add(okButton);
            form.Controls.Add(cancelButton);

            form.AcceptButton = okButton;
            form.CancelButton = cancelButton;

            return form.ShowDialog() == DialogResult.OK ? textBox.Text : string.Empty;
        }

        private static string NormalizeEmailName(string name)
        {
            return name
                .Trim()
                .ToLower()
                .Replace(" ", ".")
                .Replace("á", "a")
                .Replace("é", "e")
                .Replace("í", "i")
                .Replace("ó", "o")
                .Replace("ö", "o")
                .Replace("õ", "o")
                .Replace("ú", "u")
                .Replace("ü", "u")
                .Replace("û", "u");
        }

        private void SaveAssignment()
        {
            if (_accountantSelector.SelectedItem is not Accountant accountant ||
                _customerSelector.SelectedItem is not CustomerWorkload customer)
            {
                MessageBox.Show("Válassz könyvelõt és ügyfelet.");
                return;
            }

            var existing = _assignments.FirstOrDefault(x => x.CustomerId == customer.Id);

            if (existing is not null)
            {
                existing.AccountantId = accountant.Id;
                existing.AccountantName = accountant.Name;
                existing.AssignedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            }
            else
            {
                _assignments.Add(new AssignmentRow
                {
                    AccountantId = accountant.Id,
                    AccountantName = accountant.Name,
                    CustomerId = customer.Id,
                    CustomerName = customer.CompanyName,
                    EstimatedHours = customer.EstimatedHours,
                    AssignedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                });
            }

            customer.AssignedAccountantName = accountant.Name;

            RecalculateAssignments();
        }

        private void AutoAssignCustomers()
        {
            if (!_accountants.Any())
            {
                MessageBox.Show(
                    "Nincs elérhetõ könyvelõ a hozzárendeléshez.",
                    "Automatikus hozzárendelés",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!_customers.Any())
            {
                MessageBox.Show(
                    "Nincs elérhetõ ügyfélterhelés. Elõször futtasd az API szinkront.",
                    "Automatikus hozzárendelés",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _assignments.Clear();

            foreach (var customer in _customers.OrderByDescending(c => c.EstimatedHours))
            {
                RecalculateAssignments();

                var selectedAccountant = _accountants
                    .Where(a =>
                        a.MonthlyCapacityHours > 0 &&
                        a.RemainingHours >= customer.EstimatedHours)
                    .OrderByDescending(a =>
                        (double)a.RemainingHours / a.MonthlyCapacityHours)
                    .ThenBy(a => a.AssignedHours)
                    .FirstOrDefault();

                if (selectedAccountant == null)
                    continue;

                if (selectedAccountant.RemainingHours < customer.EstimatedHours)
                    continue;

                _assignments.Add(new AssignmentRow
                {
                    AccountantId = selectedAccountant.Id,
                    AccountantName = selectedAccountant.Name,
                    CustomerId = customer.Id,
                    CustomerName = customer.CompanyName,
                    EstimatedHours = customer.EstimatedHours,
                    AssignedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                });

                customer.AssignedAccountantName = selectedAccountant.Name;
            }

            RecalculateAssignments();

            _customersSource.ResetBindings(false);
            _assignmentsSource.ResetBindings(false);
            _accountantsSource.ResetBindings(false);

            MessageBox.Show(
                "Automatikus hozzárendelés elkészült kapacitás alapján.",
                "Sikeres hozzárendelés",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void RemoveSelectedAccountant()
        {
            if (_accountantsGrid.CurrentRow?.DataBoundItem is not Accountant accountantToRemove)
            {
                MessageBox.Show(
                    "Válassz ki egy könyvelõt a törléshez.",
                    "Nincs kijelölt könyvelõ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Biztosan eltávolítod a következõ könyvelõt?\n\n{accountantToRemove.Name}\n\nA hozzá rendelt munkák automatikusan újra lesznek osztva a többi könyvelõ között.",
                "Könyvelõ eltávolítása",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            var assignmentsToReassign = _assignments
                .Where(a => a.AccountantId == accountantToRemove.Id)
                .ToList();

            _assignments.RemoveAll(a => a.AccountantId == accountantToRemove.Id);
            _accountants.Remove(accountantToRemove);

            foreach (var assignment in assignmentsToReassign.OrderByDescending(a => a.EstimatedHours))
            {
                RecalculateAssignments();

                var selectedAccountant = _accountants
                    .Where(a =>
                        a.MonthlyCapacityHours > 0 &&
                        a.RemainingHours >= assignment.EstimatedHours)
                    .OrderByDescending(a =>
                        (double)a.RemainingHours / a.MonthlyCapacityHours)
                    .ThenBy(a => a.AssignedHours)
                    .FirstOrDefault();

                if (selectedAccountant == null)
                {
                    assignment.AccountantId = 0;
                    assignment.AccountantName = "Nincs elég kapacitás";
                    _assignments.Add(assignment);
                    continue;
                }

                assignment.AccountantId = selectedAccountant.Id;
                assignment.AccountantName = selectedAccountant.Name;
                assignment.AssignedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                _assignments.Add(assignment);
            }

            foreach (var customer in _customers)
            {
                var matchingAssignment = _assignments.FirstOrDefault(a => a.CustomerId == customer.Id);
                customer.AssignedAccountantName = matchingAssignment?.AccountantName ?? string.Empty;
            }

            BindData();
            RecalculateAssignments();

            MessageBox.Show(
                "A könyvelõ eltávolítása és a munkák újraosztása megtörtént.",
                "Sikeres mûvelet",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void RecalculateAssignments()
        {
            _calculator.Recalculate(_accountants, _assignments);

            _accountantsSource.ResetBindings(false);
            _customersSource.ResetBindings(false);
            _assignmentsSource.ResetBindings(false);

            RefreshSummary();
        }


        private void BindData()
        {
            _accountantsSource.DataSource = _accountants;
            _customersSource.DataSource = _customers;
            _assignmentsSource.DataSource = _assignments;

            _accountantsGrid.DataSource = _accountantsSource;
            _customersGrid.DataSource = _customersSource;
            _assignmentsGrid.DataSource = _assignmentsSource;

            _accountantSelector.DataSource = _accountants.ToList();
            _accountantSelector.DisplayMember = nameof(Accountant.Name);

            _customerSelector.DataSource = _customers
                .GroupBy(c => c.CompanyName.Trim())
                .Select(g => g.First())
                .OrderBy(c => c.CompanyName)
                .ToList();

            _customerSelector.DisplayMember = nameof(CustomerWorkload.CompanyName);
        }

        private void RefreshSummary()
        {
            var totalCapacity = _accountants.Sum(x => x.MonthlyCapacityHours);
            var totalAssigned = _accountants.Sum(x => x.AssignedHours);
            var remaining = totalCapacity - totalAssigned;

            _summaryLabel.Text = $"Összkapacitás: {totalCapacity} óra | Kiosztott: {totalAssigned} óra | Szabad: {remaining} óra";
        }

        private static GroupBox CreateGroup(string title, Control content)
        {
            var group = new GroupBox
            {
                Text = title,
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            content.Dock = DockStyle.Fill;
            group.Controls.Add(content);

            return group;
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
        }

        private static DataGridViewTextBoxColumn TextColumn(string property, string header)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                Name = property
            };
        }
    }
}