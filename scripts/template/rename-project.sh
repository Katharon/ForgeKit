#!/usr/bin/env bash
set -euo pipefail

if [ "$#" -ne 1 ]; then
  echo "Usage: $0 NewProjectName"
  exit 1
fi

NEW_NAME="$1"
OLD_NAME="Project"

find . -type f \
  -not -path "./.git/*" \
  -not -path "./node_modules/*" \
  -not -path "./.next/*" \
  -print0 | xargs -0 sed -i "s/${OLD_NAME}/${NEW_NAME}/g"

find . -depth -name "*${OLD_NAME}*" | while read -r path; do
  new_path="$(echo "$path" | sed "s/${OLD_NAME}/${NEW_NAME}/g")"
  mv "$path" "$new_path"
done
