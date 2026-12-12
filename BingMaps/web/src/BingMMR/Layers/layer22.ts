export interface Layer22Options { visible: boolean; opacity: number; }
export class Layer22 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer22Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
