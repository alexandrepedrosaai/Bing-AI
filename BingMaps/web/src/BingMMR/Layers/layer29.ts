export interface Layer29Options { visible: boolean; opacity: number; }
export class Layer29 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer29Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
