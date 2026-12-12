export interface Layer02Options { visible: boolean; opacity: number; }
export class Layer02 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer02Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
