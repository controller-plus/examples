// Build a disposable offline player. The original game and its Library stay untouched.
import {spawnSync} from 'node:child_process';
import {copyFileSync,cpSync,existsSync,mkdtempSync,readFileSync,rmSync} from 'node:fs';
import {join,resolve} from 'node:path';
import {tmpdir} from 'node:os';
import {fileURLToPath} from 'node:url';

const root = fileURLToPath(new URL('../', import.meta.url));
const editor = process.env.UNITY_EDITOR;
if (!editor || !existsSync(editor) || process.platform !== 'darwin')
  throw new Error('Set UNITY_EDITOR to the Unity editor executable on a Mac with Mac build support.');
const dir = mkdtempSync(join(tmpdir(), 'puck-checks-'));
const project = join(dir, 'PuckDuel');
const app = join(dir, 'Checks.app');
const result = join(dir, 'result.txt');
function run(exe, args, name, timeout) {
  const log = join(dir,name+'.log');
  const proc = spawnSync(exe,[...args,'-logFile',log],{
    env:{...process.env, PUCK_DUEL_BUILD:app, PUCK_CHECK_RESULT:result},
    cwd:dir, timeout, killSignal:'SIGKILL', stdio:'ignore'
  });
  if (existsSync(result)) process.stdout.write(readFileSync(result,'utf8'));
  if (proc.error || proc.status !== 0) {
    if (existsSync(log)) console.error(readFileSync(log,'utf8').split('\n')
      .filter(s=>/error CS|Exception:|BuildFailed/.test(s)).slice(-5).join('\n'));
    throw proc.error ?? new Error(name+' failed with status '+proc.status);
  }
}
try {
  for(const sub of ['Assets','Packages','ProjectSettings'])
    cpSync(join(root,'unity/PuckDuel',sub),join(project,sub),{recursive:true});
  copyFileSync(join(root,'tests/puck-duel/PickerChecks.cs'),join(project,'Assets/PickerChecks.cs'));
  run(resolve(editor),['-batchmode','-nographics','-quit','-projectPath',project,
    '-executeMethod','PuckDuelBuild.BuildMac'],'build',600000);
  run(join(app,'Contents/MacOS/Puck Duel'),['-batchmode','-nographics','--offline'],'player',60000);
  if(!existsSync(result) || !readFileSync(result,'utf8').endsWith('PASS\n'))
    throw new Error('The offline checks did not complete.');
} finally {
  rmSync(dir,{recursive:true,force:true});
}
