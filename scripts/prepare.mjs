// Keep the runnable examples editable while pulling only the matching SDK runtime.
import {execFileSync} from 'node:child_process';
import {cpSync, existsSync, lstatSync, mkdtempSync, readFileSync, readdirSync, rmSync} from 'node:fs';
import {tmpdir} from 'node:os';
import {join} from 'node:path';
import {fileURLToPath} from 'node:url';
const root = fileURLToPath(new URL('../', import.meta.url));
const lock = JSON.parse(readFileSync(join(root,'sdk-lock.json'),'utf8'));
if (!/^\d+\.\d+\.\d+$/.test(lock.version) || !/^[0-9a-f]{40}$/.test(lock.commit)) throw new Error('Invalid SDK pin');
const folders = ['src','web','adapters','assets','testing','vendor','integrations','schema'];
const directory = mkdtempSync(join(tmpdir(),'controller-plus-sdk-'));
const git = (...args) => execFileSync('git',args,{cwd:directory,encoding:'utf8'}).trim();
function matches(a,b) {
  const left=lstatSync(a), right=lstatSync(b);
  if(left.isFile())return right.isFile() && readFileSync(a).equals(readFileSync(b));
  if(!left.isDirectory() || !right.isDirectory())return false;
  const children=readdirSync(a);
  return children.length===readdirSync(b).length && children.every(n=>existsSync(join(b,n)) && matches(join(a,n),join(b,n)));
}
try {
  git('clone','--quiet','--depth','1','--branch','v'+lock.version,'--no-checkout','https://github.com/controller-plus/sdk.git','.');
  if (git('rev-parse','HEAD') !== lock.commit) throw new Error('The SDK tag changed. Check sdk-lock.json.');
  git('restore','--worktree','--source=HEAD','--',...folders);
  for (const folder of folders) {
    const target=join(root,folder);
    if(existsSync(target) && !matches(join(directory,folder),target))
      throw new Error('Move '+folder+' aside first. Setup keeps existing changes.');
  }
  for (const folder of folders) {
    const target=join(root,folder);
    if(!existsSync(target)) cpSync(join(directory,folder),target,{recursive:true,force:false,errorOnExist:true});
  }
  console.log('Controller+ SDK '+lock.version+' is ready. Run npm start for the side picker.');
} finally {
  rmSync(directory,{recursive:true,force:true});
}
