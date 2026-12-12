export interface Layer01Options { visible: boolean; opacity: number; }
export class Layer01 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer01Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
