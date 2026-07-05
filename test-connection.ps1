# PostgreSQL Connection Tester for ContactsApp
Write-Host "PostgreSQL Connection Tester" -ForegroundColor Cyan
Write-Host "============================" -ForegroundColor Cyan
Write-Host ""

# Connection parameters
$connectionStrings = @(
	"Host=localhost;Port=5432;Database=contactsdb;Username=postgres;Password=postgres",
	"Host=localhost;Port=5432;Database=contactsdb;Username=postgres;Password=admin",
	"Host=127.0.0.1;Port=5432;Database=contactsdb;Username=postgres;Password=postgres",
	"Host=localhost;Port=5433;Database=contactsdb;Username=postgres;Password=postgres"
)

Write-Host "Testing common connection strings..." -ForegroundColor Yellow
Write-Host ""

$foundWorking = $false

foreach ($connStr in $connectionStrings) {
	$maskedConnStr = $connStr -replace 'Password=[^;]+', 'Password=****'
	Write-Host "Trying: $maskedConnStr" -ForegroundColor Gray

	try {
		# Load Npgsql assembly
		Add-Type -Path "$env:USERPROFILE\.nuget\packages\npgsql\9.0.2\lib\net8.0\Npgsql.dll"

		$conn = New-Object Npgsql.NpgsqlConnection($connStr)
		$conn.Open()

		Write-Host "✓ SUCCESS! Connection established." -ForegroundColor Green
		Write-Host ""
		Write-Host "Working connection string:" -ForegroundColor Green
		Write-Host $connStr -ForegroundColor White

		# Test query
		$cmd = $conn.CreateCommand()
		$cmd.CommandText = "SELECT version()"
		$version = $cmd.ExecuteScalar()

		Write-Host ""
		Write-Host "PostgreSQL Version:" -ForegroundColor Cyan
		Write-Host $version -ForegroundColor White

		$conn.Close()
		$foundWorking = $true
		break
	}
	catch {
		Write-Host "✗ Failed: $($_.Exception.Message)" -ForegroundColor Red
		Write-Host ""
	}
}

if (-not $foundWorking) {
	Write-Host ""
	Write-Host "===== MANUAL CONFIGURATION NEEDED =====" -ForegroundColor Yellow
	Write-Host ""
	Write-Host "None of the default connection strings worked." -ForegroundColor Red
	Write-Host ""
	Write-Host "Common issues and solutions:" -ForegroundColor Yellow
	Write-Host ""
	Write-Host "1. Wrong Password:" -ForegroundColor Cyan
	Write-Host "   - Check your PostgreSQL password for user 'postgres'" -ForegroundColor Gray
	Write-Host "   - Update in: Data\DatabaseContext.cs (line ~11)" -ForegroundColor Gray
	Write-Host ""
	Write-Host "2. Wrong Port:" -ForegroundColor Cyan
	Write-Host "   - PostgreSQL might be running on port 5433 instead of 5432" -ForegroundColor Gray
	Write-Host "   - Check in pgAdmin or PostgreSQL installation" -ForegroundColor Gray
	Write-Host ""
	Write-Host "3. Connection not allowed:" -ForegroundColor Cyan
	Write-Host "   - Edit pg_hba.conf to allow local connections" -ForegroundColor Gray
	Write-Host "   - Add: host all all 127.0.0.1/32 md5" -ForegroundColor Gray
	Write-Host ""
	Write-Host "4. PostgreSQL service not running:" -ForegroundColor Cyan
	Write-Host "   - Check if PostgreSQL service is running in Services" -ForegroundColor Gray
	Write-Host ""

	Write-Host "To fix in the app:" -ForegroundColor Yellow
	Write-Host "1. Open the Settings page in the app" -ForegroundColor White
	Write-Host "2. Update the connection string with your correct password/port" -ForegroundColor White
	Write-Host "3. Click 'Test Connection'" -ForegroundColor White
	Write-Host "4. Click 'Save Connection String'" -ForegroundColor White
	Write-Host "5. Click 'Initialize Database'" -ForegroundColor White
}

Write-Host ""
Write-Host "Press any key to continue..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
