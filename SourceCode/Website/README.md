# Install all dependencies listed in package.json

npm install

# Start the Angular development server (default: http://localhost:4200)

ng serve

# Run Angular dev server over HTTPS using a CRT certificate and KEY file (default: https://localhost:4200)

ng serve --ssl --ssl-cert ssl\localhost+2.pem --ssl-key ssl\localhost+2-key.pem

# Create cert (ssl)

## Install Chocolatey on Windows

1. Open PowerShell as Administrator.

2. Run the following command to install Chocolatey
   Set-ExecutionPolicy Bypass -Scope Process -Force; `[System.Net.ServicePointManager]::SecurityProtocol =`
   [System.Net.ServicePointManager]::SecurityProtocol -bor 3072; `
   iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))

3. Close and reopen PowerShell, then verify Chocolatey is installed:
   choco -v

## Install mkcert via Chocolatey

1. Run in Powershell (Administrator)
   choco install mkcert -y
2. Verify the íntallation
   mkcert -version

## Generate a Local Certificate Authority (CA)

mkcert -install

## Generate SSL Certificates for Localhost

mkcert localhost 127.0.0.1 ::1
