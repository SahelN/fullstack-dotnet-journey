param(
    [Parameter(Mandatory)]
    [ValidateSet("before", "after")]
    [string]$Name
)

Remove-TypeData System.Array -ErrorAction SilentlyContinue

$base = "http://localhost:5132/api/v1"
$folder = Join-Path $PSScriptRoot "snapshots\$Name"
New-Item -ItemType Directory -Path $folder -Force | Out-Null

$requests = @{
    "movies"   = "$base/movies"
    "details"  = "$base/movies/1/details"
    "actors"   = "$base/actors"
    "reviews"  = "$base/movies/1/reviews"
    "genres"   = "$base/reports/genres/popular"
    "top5"     = "$base/reports/movies/top5pergenre"
}

foreach ($key in $requests.Keys) {
    $response = Invoke-WebRequest -Uri $requests[$key] -UseBasicParsing
    $pretty = ConvertTo-Json -InputObject ($response.Content | ConvertFrom-Json) -Depth 10
    Set-Content -Path "$folder\$key.json" -Value $pretty -Encoding utf8
    Write-Host "$key -> $($response.StatusCode)"
}

Write-Host "Saved to $folder"

if ($Name -eq "after") {
    $before = Join-Path $PSScriptRoot "snapshots\before"
    $after  = Join-Path $PSScriptRoot "snapshots\after"

    git diff --no-index $before $after

    if ($LASTEXITCODE -eq 0) {
        Write-Host "No differences - safe to commit" -ForegroundColor Green
    } else {
        Write-Host "Differences found - check before commit" -ForegroundColor Red
    }
}