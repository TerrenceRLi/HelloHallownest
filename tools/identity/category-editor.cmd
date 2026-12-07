@echo off
cd /d "%~dp0..\.."
start "" http://127.0.0.1:8765/categories.html
py -3 tools\identity\catserver.py
