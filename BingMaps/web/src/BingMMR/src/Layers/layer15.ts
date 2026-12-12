export interface Layer15Options { visible: boolean; opacity: number; }
export class Layer15 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer15Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
