import { dotnet } from './_framework/dotnet.js';

const canvas = document.getElementById('canvas');

const { getAssemblyExports, getConfig, runMain } =
    await dotnet.create();

const config = getConfig();
const exports = await getAssemblyExports(config.mainAssemblyName);

dotnet.instance.Module.canvas = canvas;

await runMain();

canvas.focus();

canvas.addEventListener('click', () => canvas.focus());

function mainLoop() {
    exports.GameOfLife.Program.UpdateFrame();
    requestAnimationFrame(mainLoop);
}

requestAnimationFrame(mainLoop);

window.addEventListener('keydown', (event) => {
    if (event.code === 'Space') {
        event.preventDefault();
    }
});