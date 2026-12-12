export interface Layer27Options { visible: boolean; opacity: number; }
export class Layer27 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer27Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
