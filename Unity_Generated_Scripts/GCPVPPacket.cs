// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPVPPacket : IMessage<GCPVPPacket>
    {
        private static readonly MessageParser<GCPVPPacket> _parser = new MessageParser<GCPVPPacket>(() => new GCPVPPacket());
        
        public static MessageParser<GCPVPPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPVPPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_src_;
        public uint VidSrc
        {
            get { return vid_src_; }
            set { vid_src_ = value; }
        }

        private uint vid_dst_;
        public uint VidDst
        {
            get { return vid_dst_; }
            set { vid_dst_ = value; }
        }

        private uint mode_;
        public uint Mode
        {
            get { return mode_; }
            set { mode_ = value; }
        }

        public GCPVPPacket Clone() { return new GCPVPPacket(this); }

        public GCPVPPacket(GCPVPPacket other) : this()
        {
            vid_src_ = other.vid_src_;
            vid_dst_ = other.vid_dst_;
            mode_ = other.mode_;
        }

        public override bool Equals(object other) { return Equals(other as GCPVPPacket); }
        
        public bool Equals(GCPVPPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPVPPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
