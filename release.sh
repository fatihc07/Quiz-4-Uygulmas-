#!/usr/bin/env bash
set -euo pipefail

# Kullanım: ./release.sh [sürüm_numarası]
# Örnek:    ./release.sh v1.0.0

VERSION="${1:-}"
NOTES_FILE="sürüm notları.md"

if [[ -z "$VERSION" ]]; then
    read -r -p "Sürüm numarasını girin (ör. v1.0.0): " VERSION
fi

if [[ -z "$VERSION" ]]; then
    echo "Hata: Sürüm numarası boş olamaz."
    exit 1
fi

if [[ "$VERSION" != v* ]]; then
    VERSION="v$VERSION"
fi

if [[ ! -f "$NOTES_FILE" ]]; then
    echo "Hata: '$NOTES_FILE' dosyası bulunamadı."
    exit 1
fi

# Git değişikliklerini gönder
git add -A
if ! git diff --cached --quiet; then
    git commit -m "Release $VERSION"
else
    echo "Commit edilecek yeni değişiklik yok, mevcut HEAD ile devam ediliyor."
fi

CURRENT_BRANCH=$(git rev-parse --abbrev-ref HEAD)
git push origin "$CURRENT_BRANCH"

# GitHub Release oluştur
gh release create "$VERSION" \
    --title "$VERSION" \
    --notes-file "$NOTES_FILE"

echo "Başarılı! $VERSION sürümü '$NOTES_FILE' kullanılarak GitHub Releases üzerinde yayınlandı."
