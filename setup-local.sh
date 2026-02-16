#!/bin/bash
# ============================================================
# CricketSocial Modern Solution — Local Setup for macOS
# ============================================================
# Run this script from: ~/Desktop/Hexacorpcopy/ModernSolution
# It will prompt for your sudo password during Homebrew steps.
# ============================================================

set -e

echo "============================================"
echo "  🏏 CricketSocial — Local Setup Script"
echo "============================================"
echo ""

# ── Step 1: Update Homebrew ──
echo "📦 Step 1/7: Updating Homebrew..."
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
echo "✅ Homebrew updated"
echo ""

# ── Step 2: Install .NET 8 SDK ──
echo "📦 Step 2/7: Installing .NET 8 SDK..."
brew install --cask dotnet-sdk
echo "✅ .NET 8 installed: $(dotnet --version)"
echo ""

# ── Step 3: Install MySQL 8 ──
echo "📦 Step 3/7: Installing MySQL 8..."
brew install mysql
echo "✅ MySQL installed"
echo ""

# ── Step 4: Start MySQL & Create Database ──
echo "🗄️  Step 4/7: Starting MySQL & creating database..."
brew services start mysql
sleep 3

# Set root password and create database
mysql -u root <<EOF
ALTER USER 'root'@'localhost' IDENTIFIED BY 'devpassword';
CREATE DATABASE IF NOT EXISTS cricketsocial;
FLUSH PRIVILEGES;
EOF
echo "✅ MySQL started, database 'cricketsocial' created"
echo ""

# ── Step 5: Restore & Build Backend ──
echo "🔧 Step 5/7: Restoring backend packages..."
cd backend/CricketSocial.API
dotnet restore
dotnet build
echo "✅ Backend built successfully"
echo ""

# ── Step 6: Run EF Core Migrations ──
echo "🗄️  Step 6/7: Running database migrations..."
dotnet tool install --global dotnet-ef 2>/dev/null || true
export PATH="$PATH:$HOME/.dotnet/tools"
dotnet ef migrations add InitialCreate
dotnet ef database update
echo "✅ Database tables created"
echo ""

# ── Step 7: Install Frontend Dependencies ──
echo "📦 Step 7/7: Installing frontend packages..."
cd ../../frontend
npm install
echo "✅ Frontend dependencies installed"
echo ""

echo "============================================"
echo "  ✅ Setup Complete! Now run:"
echo ""
echo "  Terminal 1 (Backend):"
echo "    cd backend/CricketSocial.API && dotnet run"
echo ""
echo "  Terminal 2 (Frontend):"
echo "    cd frontend && npm run dev"
echo ""
echo "  Then open: http://localhost:5173"
echo "============================================"
