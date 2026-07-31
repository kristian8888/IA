Describe 'M365 Admin Toolkit' {
    It 'does not use the legacy message trace cmdlet' {
        $legacyName = 'Get-' + 'MessageTrace'
        $content = Get-ChildItem $PSScriptRoot/.. -Recurse -File -Include *.ps1,*.psm1 | ForEach-Object { Get-Content $_.FullName -Raw }
        ($content -join "`n") | Should -Not -Match "(?<!V2)\b$legacyName\b"
        ($content -join "`n") | Should -Match 'Get-MessageTraceV2'
    }
    It 'contains required project metadata' {
        Test-Path "$PSScriptRoot/../README.md" | Should -BeTrue
        Test-Path "$PSScriptRoot/../LICENSE" | Should -BeTrue
        Test-Path "$PSScriptRoot/../Config/config.json" | Should -BeTrue
    }
}
