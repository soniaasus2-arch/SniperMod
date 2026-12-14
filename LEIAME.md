# Sniper (Among Us, BepInEx + MiraAPI)

## Compilar pelo celular
1. Crie um repositório no GitHub (site, no navegador).
2. Envie todos os arquivos mantendo os caminhos. Para o workflow, use
   "Add file > Create new file", digite `.github/workflows/build.yml` e cole o conteúdo.
3. Os arquivos `.png` precisam ficar em `Resources/` (os PNGs todos; envie pelo "Upload files" dentro dessa pasta;
   se a pasta não existir, crie antes um arquivo `Resources/a.txt`).
4. Aba Actions > build > baixe o artefato `SniperMod` (um zip com a DLL).

## Instalar
No Starlight, instale MiraAPI e Reactor e adicione `SniperMod.dll`.
Todos na sala precisam do mesmo mod.

## Controles
Mirar liga/desliga a mira. Toque ou arraste no mapa para apontar. Zoom muda o campo de visão.
Respirar para o tremor por 3 s. Atirar dispara.
Se já enviou a versão anterior, apague `SniperButton.cs` do repositório.
