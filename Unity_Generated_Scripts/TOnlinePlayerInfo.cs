// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TOnlinePlayerInfo : IMessage<TOnlinePlayerInfo>
    {
        private static readonly MessageParser<TOnlinePlayerInfo> _parser = new MessageParser<TOnlinePlayerInfo>(() => new TOnlinePlayerInfo());
        
        public static MessageParser<TOnlinePlayerInfo> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TOnlinePlayerInfo() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        public TOnlinePlayerInfo Clone() { return new TOnlinePlayerInfo(this); }

        public TOnlinePlayerInfo(TOnlinePlayerInfo other) : this()
        {
            pid_ = other.pid_;
            map_index_ = other.map_index_;
            channel_ = other.channel_;
        }

        public override bool Equals(object other) { return Equals(other as TOnlinePlayerInfo); }
        
        public bool Equals(TOnlinePlayerInfo other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TOnlinePlayerInfo other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
