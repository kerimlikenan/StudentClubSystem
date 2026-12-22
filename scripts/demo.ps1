param([string]$BaseUrl = 'http://127.0.0.1:5080')

$ErrorActionPreference = 'Stop'

function New-ClubDemoRecord([string]$Route, [hashtable]$Data) {
    $json = ConvertTo-Json -InputObject $Data -Compress
    Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/$Route" -ContentType 'application/json' -Body $json
}

$tag = [Guid]::NewGuid().ToString('N').Substring(0, 6)
$club = New-ClubDemoRecord 'clubs' @{ name = "Debat klubu $tag" }
$meeting = New-ClubDemoRecord "clubs/$($club.id)/events" @{
    title = 'Debat'
    venue = 'B-201'
    capacity = 1
    startsAt = [DateTimeOffset]::UtcNow.AddDays(3).ToString('o')
}

$route = "events/$($meeting.id)/registrations"
$first = New-ClubDemoRecord $route @{ studentNumber = 'ST-01' }
$second = New-ClubDemoRecord $route @{ studentNumber = 'ST-02' }
$third = New-ClubDemoRecord $route @{ studentNumber = 'ST-03' }
if ($first.status -ne 'Confirmed' -or $second.status -ne 'Waiting' -or $third.status -ne 'Waiting') {
    throw 'Unexpected initial queue'
}

Write-Output "GET /api/$route"
@($first, $second, $third) | Format-Table studentNumber, status, id
Write-Output "DELETE /api/$route/$($first.id)"
Invoke-RestMethod -Method Delete -Uri "$BaseUrl/api/$route/$($first.id)" | Out-Null
$active = Invoke-RestMethod -Uri "$BaseUrl/api/$route"
$active | Format-Table studentNumber, status, id

if ($active.Count -ne 2 -or $active[0].id -ne $second.id -or $active[0].status -ne 'Confirmed' -or
    $active[1].id -ne $third.id -or $active[1].status -ne 'Waiting') {
    throw 'Unexpected queue after cancellation'
}

Write-Output "OK  $BaseUrl/api/$route"
